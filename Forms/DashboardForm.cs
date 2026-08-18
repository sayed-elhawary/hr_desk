namespace HRSystem.Forms;

public class DashboardForm : Form
{
    public DashboardForm()
    {
        Text = "لوحة التحكم";

        RightToLeft = RightToLeft.Yes;
        RightToLeftLayout = true;

        BuildUI();
    }

    private void BuildUI()
    {
        var title = new Label
        {
            Text = "لوحة التحكم",
            Font = new Font("Segoe UI", 24, FontStyle.Bold),
            Location = new Point(40, 30),
            AutoSize = true
        };

        Controls.Add(title);

        AddCard("إجمالي الموظفين", "0", 40, 100);

        AddCard("الحاضرين اليوم", "0", 280, 100);

        AddCard("المتأخرين", "0", 520, 100);

        AddCard("الغائبين", "0", 760, 100);
    }

    private void AddCard(
        string title,
        string value,
        int x,
        int y)
    {
        var panel = new Panel
        {
            Width = 210,
            Height = 130,
            Location = new Point(x, y),
            BorderStyle = BorderStyle.FixedSingle
        };

        var lblTitle = new Label
        {
            Text = title,
            AutoSize = false,
            Width = 190,
            Height = 35,
            Location = new Point(10, 15),
            TextAlign = ContentAlignment.MiddleCenter,
            Font = new Font("Segoe UI", 11)
        };

        var lblValue = new Label
        {
            Text = value,
            AutoSize = false,
            Width = 190,
            Height = 50,
            Location = new Point(10, 60),
            TextAlign = ContentAlignment.MiddleCenter,
            Font = new Font("Segoe UI", 22, FontStyle.Bold)
        };

        panel.Controls.Add(lblTitle);
        panel.Controls.Add(lblValue);

        Controls.Add(panel);
    }
}