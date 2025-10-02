using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;
using System.Windows.Forms;

namespace ConsoleApp2
{
    public class MainForm1:Form
    {
        Button login = new Button();
        TextBox username = new TextBox();
        TextBox password = new TextBox();


        public MainForm1()
        {
            this.Text = "forma za prijavu";
            this.Size = new System.Drawing.Size(100, 100);
            username.Text="ko"

        }
    }
}
