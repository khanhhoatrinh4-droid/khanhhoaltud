using System.Net;

namespace Gourmet.WinForms;

internal abstract class WorkspaceForm : Form
{
    internal bool Busy { get; private set; }

    protected WorkspaceForm()
    {
        Font = new Font("Segoe UI", 10);
        ForeColor = ManagementForm.Navy;
        BackColor = ManagementForm.Canvas;
        Padding = new Padding(18);
    }

    protected async Task RunAsync(Func<Task> action)
    {
        if (Busy || IsDisposed) return;
        Busy = true;
        UseWaitCursor = true;
        try
        {
            await action();
        }
        catch (ApiException ex) when (ex.StatusCode == HttpStatusCode.Unauthorized)
        {
            if (IsDisposed) return;
            if (Modal) DialogResult = DialogResult.Abort;
            else if (TopLevelControl is FormMainShell shell) shell.DialogResult = DialogResult.Abort;
        }
        catch (Exception ex) when (ex is ApiException or HttpRequestException or OperationCanceledException or System.Text.Json.JsonException)
        {
            if (!IsDisposed) MessageBox.Show(this, ex is ApiException ? ex.Message : "Không nhận được kết quả từ API. Kiểm tra kết nối và dữ liệu trước khi thử lại.", "Thông báo");
        }
        finally
        {
            Busy = false;
            if (!IsDisposed) UseWaitCursor = false;
        }
    }
}
