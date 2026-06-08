using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EmulatedC3BrdigeServer
{
    public partial class ToggleButton : Button
    {

        public Color SecondBackColor = Color.FromKnownColor(KnownColor.Highlight);
        private Color BackgroundColor = DefaultBackColor;
        private bool isToggled = false;
        private bool ColorLock = false;

        public ToggleButton()
        {
            InitializeComponent();
            BackgroundColor = DefaultBackColor;
            Click += OnToggleClick;
        }

        public ToggleButton(IContainer container)
        {
            container.Add(this);

            InitializeComponent();

            BackgroundColor = DefaultBackColor;
            Click += OnToggleClick;
        }

        private void OnToggleClick(object sender, EventArgs e)
        {
            isToggled = !isToggled;
            ColorLock = true;
            BackColor = isToggled ? SecondBackColor : BackgroundColor;
            ColorLock = false;
        }

        public new Color BackColor
        {
            get => BackgroundColor;
            set => _ = ColorLock ? base.BackColor = value : BackgroundColor = base.BackColor = value;
        }

        public bool IsChecked => isToggled;
    }
}
