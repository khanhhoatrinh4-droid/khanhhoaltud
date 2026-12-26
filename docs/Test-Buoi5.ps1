#requires -Version 7.2
param([ValidateSet('Debug', 'Release')][string]$Configuration = 'Debug')
$ErrorActionPreference = 'Stop'
$api = Join-Path $PSScriptRoot '../Gourmet.API'
$name = 'GourmetTest_' + [guid]::NewGuid().ToString('N')
$server = 'Server=(localdb)\MSSQLLocalDB;Integrated Security=true;TrustServerCertificate=true;Pooling=false'
$url = 'http://127.0.0.1:51875'
function Confirm-Test($condition, $label) {
    if (!$condition) { throw $label }
    Write-Host "OK  $label"
}
function Get-State {
    $cmd = $db.CreateCommand()
    $cmd.CommandText = "SELECT CONCAT((SELECT COUNT(*) FROM Orders), '/',
              (SELECT COUNT(*) FROM OrderDetails), '/',
              (SELECT StockQuantity FROM Products WHERE ProductId=1), '/',
              (SELECT StockQuantity FROM Products WHERE ProductId=5), '/',
              (SELECT RewardPoints FROM Customers WHERE CustomerId=1))"
    $cmd.ExecuteScalar()
}
function Invoke-Route($path, $method='GET', $body=$null, $expected=200, $headers=$admin) {
    $result = Invoke-RestMethod "$url/api/$path" -Method $method -Headers $headers -Body $body -ContentType 'application/json' -SkipHttpErrorCheck -StatusCodeVariable status
    if ($status -ne $expected) { throw "$path HTTP $status $($result | ConvertTo-Json -Depth 5)" }
    $result
}
function Get-Login($user) {
    $login = Invoke-Route 'auth/login' POST (@{username=$user;password='123456'} | ConvertTo-Json) 200 @{}
    @{Authorization="Bearer $($login.token)"}
}
$process = [Diagnostics.Process]::new()
$start = $process.StartInfo
$start.FileName = 'dotnet'
$start.WorkingDirectory = $api
$start.Arguments = "bin/$Configuration/net8.0/Gourmet.API.dll --urls $url"
$start.UseShellExecute = $false
$start.CreateNoWindow = $true
$start.RedirectStandardOutput = $true
$start.Environment['ConnectionStrings__DefaultConnection'] = "$server;Database=$name"
$start.Environment['ASPNETCORE_ENVIRONMENT'] = 'Development'
$start.Environment['UseHttpsRedirection'] = 'false'
$db = [System.Data.SqlClient.SqlConnection]::new("$server;Database=$name")
try {
    if (Get-NetTCPConnection -LocalPort 51875 -State Listen -ErrorAction SilentlyContinue) {
        throw 'Cổng thử nghiệm 51875 đang được dùng.'
    }
    $null = $process.Start()
    $output = $process.StandardOutput.ReadToEndAsync()
    foreach ($attempt in 1..40) {
        if ($process.HasExited) { throw $output.Result }
        try { $null = Invoke-RestMethod "$url/swagger/v1/swagger.json"; break }
        catch { Start-Sleep -Milliseconds 500 }
    }
    $db.Open()
    $admin = Get-Login admin01
    $cashier = Get-Login cashier01
    $warehouse = Get-Login ware01
    $null = Invoke-Route invoices GET $null 403 $warehouse
    $history = Invoke-Route invoices
    $mine = Invoke-Route invoices GET $null 200 $cashier
    Confirm-Test ($history.total -eq 15 -and $mine.total -gt 0 -and $mine.total -lt 15 -and
        !($mine.rows | Where-Object CashierUsername -ne cashier01)) 'Phân quyền lịch sử hóa đơn'
    $catalog = Invoke-Route 'products?keyword=1' GET $null 200 $cashier
    Confirm-Test ($catalog[0].productId -eq 1 -and $catalog[0].barcode -eq '893456789001') 'Tra mã SP tại quầy'
    $list = Invoke-Route products GET $null 200 $cashier
    Confirm-Test ($list.Count -eq 40) 'Thu ngân xem được danh sách sản phẩm'
    $sample = $catalog[0] | ConvertTo-Json
    $null = Invoke-Route products POST $sample 403 $cashier
    $null = Invoke-Route products/1 PUT $sample 403 $cashier
    $null = Invoke-Route products/1 DELETE $null 403 $cashier
    Write-Host 'OK  API chặn thu ngân thêm, sửa và xóa sản phẩm'
    $initial = Get-State
    Confirm-Test ($initial -eq '15/23/150/110/150') "Dữ liệu gốc $initial"
    $cmd = $db.CreateCommand()
    $cmd.CommandText = "SELECT COUNT(*) FROM Orders o OUTER APPLY
        (SELECT SUM(Quantity) qty, SUM(LineTotal) amount FROM OrderDetails d WHERE d.OrderId=o.OrderId) t
        WHERE t.qty IS NULL OR t.qty<>o.TotalItems OR t.amount<>o.FinalAmount OR FLOOR(t.amount/10000)<>o.RewardPoints"
    Confirm-Test ($cmd.ExecuteScalar() -eq 0) 'Tổng tiền, số lượng và điểm của 15 hóa đơn mẫu'
    $barcode = 'ado-products/barcode/893456789001'
    $product = Invoke-Route $barcode
    $times = 1..11 | ForEach-Object { (Measure-Command { Invoke-Route $barcode }).TotalMilliseconds } | Sort-Object
    Confirm-Test ($product.price -eq 35000) "Mã vạch, trung vị 11 lần sau khởi động $([math]::Round($times[5],2)) ms"
    $null = Invoke-Route 'ado-products/barcode/unknown' GET $null 404
    Confirm-Test ((Invoke-Route 'ado-products/disconnected-cache').Count -eq 40) 'DataTable đủ hàng'
    $low = Invoke-Route 'ado-products/filter-stock?minStock=50'
    Confirm-Test ($low.Count -gt 0 -and ($low.stockQuantity | Measure-Object -Maximum).Maximum -le 50) 'Lọc tồn kho'
    $categories = Invoke-Route categories
    $counts = Invoke-Route 'ado-products/count-by-category'
    Confirm-Test ($categories.Count -eq 20 -and $counts.Count -eq 20 -and
        !($counts | Where-Object total -ne 2)) '20 danh mục, mỗi danh mục có 2 sản phẩm'
    $quick = 'reports/quick?date=2026-10-01'
    $personal = Invoke-Route "$quick&cashierUsername=cashier02" GET $null 200 $cashier
    Confirm-Test ($personal.totalOrders -eq 2 -and $personal.totalRevenue -eq 527000 -and
        $personal.bestSeller -eq 'Sốt cà chua basil Ý 350 g') 'Doanh thu và hàng bán chạy chỉ tính theo tài khoản đăng nhập'
    $store = Invoke-Route $quick
    Confirm-Test ($store.totalOrders -eq 3 -and $store.totalRevenue -eq 1177000) 'Admin xem doanh thu toàn cửa hàng'
    $empty = Invoke-Route $quick GET $null 200 (Get-Login cashier06)
    Confirm-Test ($empty.totalRevenue -eq 0 -and $empty.totalOrders -eq 0 -and !$empty.bestSeller) 'Thu ngân chưa có đơn'
    $null = Invoke-Route $quick GET $null 403 $warehouse
    foreach ($route in 'reports/revenue-by-cashier','reports/revenue-by-date-range','reports/top5-selling-products') {
        $null = Invoke-Route $route GET $null 403 $cashier
    }
    $sales = Invoke-Route 'reports/revenue-by-cashier'
    Confirm-Test ($sales.Count -eq 5 -and ($sales.totalOrders | Measure-Object -Sum).Sum -eq 15) '5 thu ngân, 15 hóa đơn'
    $day = Invoke-Route 'reports/revenue-by-date-range?fromDate=2026-10-01&toDate=2026-10-01'
    Confirm-Test (($day.totalRevenue | Measure-Object -Sum).Sum -eq 1177000) 'Tính cả ngày cuối'
    Confirm-Test ((Invoke-Route 'reports/top5-selling-products').Count -eq 5) 'Top 5'
    $null = Invoke-Route checkout POST '{"items":[{"productId":1,"quantity":1,"price":1}]}' 400
    $null = Invoke-Route checkout POST '{"items":[{"productId":1,"quantity":1}],"cashReceived":100}' 400
    $null = Invoke-Route checkout POST '{"items":[{"productId":1,"quantity":0}]}' 400
    Confirm-Test ((Get-State) -eq $initial) 'Từ chối giá sai, thiếu tiền và số lượng bằng 0'
    $bad = '{"customerId":1,"items":[{"productId":1,"quantity":1},{"productId":2,"quantity":999}]}'
    $null = Invoke-Route checkout POST $bad 400
    Confirm-Test ((Get-State) -eq $initial) 'Rollback khi mặt hàng thứ hai thiếu tồn'
    $good = '{"cashierUsername":"cashier01","customerId":1,"items":[{"productId":1,"quantity":2,"unitPrice":35000},{"productId":5,"quantity":3,"unitPrice":79000}]}'
    $order = Invoke-Route checkout POST $good 200 $cashier
    Confirm-Test ($order.finalAmount -eq 307000 -and (Get-State) -eq '16/25/148/107/180') 'Thanh toán, chi tiết, tồn và điểm'
    $invoicePath = "invoices?keyword=$($order.orderCode)"
    $invoice = Invoke-Route $invoicePath GET $null 200 $cashier
    $items = $invoice.rows[0].items
    Confirm-Test ($invoice.total -eq 1 -and $items.Count -eq 2 -and $items[0].productId -eq 1 -and
        $items[0].barcode -eq '893456789001' -and $items[0].unitPrice -eq 35000 -and
        ($items.lineTotal | Measure-Object -Sum).Sum -eq 307000) 'Chi tiết hóa đơn và mã sản phẩm'
    $byBarcode = Invoke-Route 'invoices?keyword=893456789005'
    Confirm-Test ($byBarcode.rows.orderId -contains $order.orderId) 'Tra hóa đơn theo mã vạch'
    $other = Invoke-Route $invoicePath GET $null 200 (Get-Login cashier02)
    Confirm-Test ($other.total -eq 0) 'Thu ngân khác không xem được đơn qua mã'
    $cancel = "checkout/cancel/$($order.orderId)"
    $null = Invoke-Route $cancel DELETE $null 403 $cashier
    $null = Invoke-Route $cancel DELETE
    $null = Invoke-Route $cancel DELETE $null 400
    Confirm-Test ((Invoke-Route $invoicePath).total -eq 0) 'Không hiển thị hóa đơn đã hủy'
    Confirm-Test ((Get-State) -eq $initial) 'Hoàn kho và điểm đúng một lần'
    $client = [Net.Http.HttpClient]::new()
    $tasks = foreach ($user in $cashier,(Get-Login cashier02)) {
        $request = [Net.Http.HttpRequestMessage]::new('POST',"$url/api/checkout")
        $request.Headers.Add('Authorization',$user.Authorization)
        $request.Content = [Net.Http.StringContent]::new('{"items":[{"productId":1,"quantity":150}]}',[Text.Encoding]::UTF8,'application/json')
        $client.SendAsync($request)
    }
    $responses = $tasks | ForEach-Object { $_.GetAwaiter().GetResult() }
    Confirm-Test ((($responses.StatusCode.value__ | Sort-Object) -join ',') -eq '200,400') 'Hai thu ngân, một đơn thành công'
    $sold = ($responses | Where-Object IsSuccessStatusCode).Content.ReadAsStringAsync().Result | ConvertFrom-Json
    $null = Invoke-Route "checkout/cancel/$($sold.orderId)" DELETE
    Confirm-Test ((Get-State) -eq $initial) 'Khách lẻ và đối soát cuối'
}
finally {
    $db.Dispose()
    if ($output) {
        if (!$process.HasExited) { $process.Kill(); $process.WaitForExit() }
        $output.Result | Set-Content "$env:TEMP/$name.log"
    }
    $master = [System.Data.SqlClient.SqlConnection]::new("$server;Database=master")
    $master.Open()
    $drop = $master.CreateCommand()
    $drop.CommandText = "DROP DATABASE IF EXISTS [$name]"
    $null = $drop.ExecuteNonQuery()
    $master.Dispose()
}
