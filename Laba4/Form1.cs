namespace Laba4;

public partial class Form1 : Form
{
    // Последовательность фонов формы, переключаемая по нажатию на кнопку
    private readonly Color[] _colors = { Color.Green, Color.LightBlue, Color.Khaki, Color.WhiteSmoke };
    private int _index;

    public Form1()
    {
        InitializeComponent();
    }

    private void button1_Click(object sender, EventArgs e)
    {
        this.BackColor = _colors[_index];
        _index = (_index + 1) % _colors.Length;
    }
}
