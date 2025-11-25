using System.Windows.Forms;
using System.Drawing;

public class TransparentPictureBox : PictureBox
{
    public TransparentPictureBox()
    {
        // Define o estilo de controle para permitir a transparência
        SetStyle(ControlStyles.SupportsTransparentBackColor, true);
        SetStyle(ControlStyles.Opaque, true);
        this.BackColor = Color.Transparent;
    }

    // Sobrescreve o método de desenho de fundo
    protected override void OnPaintBackground(PaintEventArgs pevent)
    {
        // Não chama o método base
    }

    // Sobrescreve o método de desenho para garantir que o fundo seja desenhado corretamente
    protected override void OnPaint(PaintEventArgs pe)
    {
        // Desenha o fundo do controle pai (o formulário com o GIF)
        if (Parent != null)
        {
            // Pede ao pai para desenhar a área onde este controle está
            pe.Graphics.TranslateTransform(-Left, -Top);
            Parent.InvokePaint(Parent, pe.Graphics.ClipBounds);
            pe.Graphics.TranslateTransform(Left, Top);
        }

        // Desenha a imagem do PictureBox por cima
        base.OnPaint(pe);
    }
}
