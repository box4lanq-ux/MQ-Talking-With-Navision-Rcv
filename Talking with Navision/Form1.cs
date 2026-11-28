using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Talking_with_Navision
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            this.Text = "Receive MSG";
            mqFromNav.Formatter = 
                mqToNav.Formatter = 
                    new System.Messaging.XmlMessageFormatter(new Type[] {typeof (String)});

            buttonRcv.Click += new EventHandler(buttonRcv_Click);

            mqToNav.ReceiveCompleted += new System.Messaging.ReceiveCompletedEventHandler(mqToNav_ReceiveCompleted);
            timer1.Enabled = true;
            timer1.Interval = 1000;
            //timer1.Tick += new EventHandler(timer1_Tick);
        }

        void timer1_Tick(object sender, EventArgs e)
        {
            mqToNav.BeginReceive(new System.TimeSpan(0, 0, 0, 30));
        }

        void mqToNav_ReceiveCompleted(object sender, System.Messaging.ReceiveCompletedEventArgs e)
        {
            // receive
            System.Messaging.Message m =
                    mqToNav.EndReceive(e.AsyncResult);
            textBoxToNav.Text = (string) m.Body;
            m.Dispose();
            // reply
            textBoxFromNav.Text = "OK. " + textBoxToNav.Text;
            mqFromNav.Send(textBoxFromNav.Text, "Navision MSMQ-BA");
        }

        void buttonRcv_Click(object sender, EventArgs e)
        {
            try
            {
                //mqToNav.Send(textBoxToNav.Text, "Navision MSMQ-BA");
                mqToNav.BeginReceive(new System.TimeSpan(0, 0, 0, 30));
                
            }
            catch (Exception exc)
            {
                labelError.Text = exc.ToString();
                
            }
            
        }
        

    }
}
