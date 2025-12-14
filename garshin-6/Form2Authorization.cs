using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using garshin_6.NewFolder1;

namespace garshin_6
{
    public partial class Form2Authorization : Form
    {
        public Form2Authorization()
        {
            InitializeComponent();
        }

        private void buttonEnter_Click(object sender, EventArgs e)
        {
            ModelEF model = new ModelEF();
            if (model.UsersHash.ToList().Any (x =>
               x.Login == logintextBox.Text &&
               x.Password == SHA256Builder.ConvertToHash(passwordtextBox.Text)))
            {
                MessageBox.Show("пользователь найден!");
                    return;

            }
            MessageBox.Show("пользователь не найден");
        }
    }
}
