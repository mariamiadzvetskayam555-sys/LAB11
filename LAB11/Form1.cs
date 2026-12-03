using System;
using System.Drawing;
using System.Windows.Forms;

namespace LAB11
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            string pokypki = "";
            string ycheba = "";
            string idei = "";

            this.Text = "Мои заметки";
            this.Size = new Size(1000, 500);
            this.StartPosition = FormStartPosition.CenterScreen;

            Panel panelTop = new Panel();
            panelTop.Height = 65;
            panelTop.Dock = DockStyle.Top;
            panelTop.BackColor = Color.Pink;

            Label labelTitle = new Label();
            labelTitle.Text = "МОИ ЗАМЕТКИ";
            labelTitle.Dock = DockStyle.Fill;
            labelTitle.TextAlign = ContentAlignment.MiddleCenter;
            labelTitle.Font = new Font("Calibri", 20, FontStyle.Bold);

            panelTop.Controls.Add(labelTitle);


            Panel panelBottom = new Panel();
            panelBottom.Height = 35;
            panelBottom.Dock = DockStyle.Bottom;
            panelBottom.BackColor = Color.Pink;

            Label labelStatus = new Label();
            labelStatus.Text = "Готово";
            labelStatus.Dock = DockStyle.Fill;
            labelStatus.TextAlign = ContentAlignment.MiddleCenter;

            panelBottom.Controls.Add(labelStatus);


            SplitContainer split = new SplitContainer();
            split.Dock = DockStyle.Fill;
            split.SplitterDistance = 60;

            Label labelList = new Label();
            labelList.Text = "Список заметок";
            labelList.Dock = DockStyle.Top;
            labelList.Height = 40;
            labelList.TextAlign = ContentAlignment.MiddleCenter;
            labelList.Font = new Font("Calibri", 12);

            ListBox listBox = new ListBox();
            listBox.Dock = DockStyle.Fill;
            listBox.Font = new Font("Calibri", 12);

            listBox.Items.Add("Покупки");
            listBox.Items.Add("Учёба");
            listBox.Items.Add("Идеи");


            split.Panel1.Controls.Add(listBox);
            split.Panel1.Controls.Add(labelList);

            TabControl tabControl = new TabControl();
            tabControl.Dock = DockStyle.Fill;

            TabPage pageNotes = new TabPage("Заметки");
            TabPage pageAbout = new TabPage("О программе");

            GroupBox groupBox = new GroupBox();
            groupBox.Text = "Текст заметки";
            groupBox.Dock = DockStyle.Fill;
            groupBox.Padding = new Padding(10);

            TextBox textBox = new TextBox();
            textBox.Multiline = true;
            textBox.Dock = DockStyle.Fill;
            textBox.ScrollBars = ScrollBars.Vertical;
            textBox.Font = new Font("Calibri", 12);

            FlowLayoutPanel flow = new FlowLayoutPanel();
            flow.Dock = DockStyle.Bottom;
            flow.Height = 55;
            flow.Padding = new Padding(5);
            flow.FlowDirection = FlowDirection.LeftToRight;

            Button buttonSave = new Button();
            buttonSave.Text = "Сохранить";
            buttonSave.Size = new Size(150, 40);
            buttonSave.Margin = new Padding(5);

            Button buttonClear = new Button();
            buttonClear.Text = "Очистить";
            buttonClear.Size = new Size(150, 40);
            buttonClear.Margin = new Padding(5);

            flow.Controls.Add(buttonSave);
            flow.Controls.Add(buttonClear);

            groupBox.Controls.Add(textBox);
            groupBox.Controls.Add(flow);

            pageNotes.Controls.Add(groupBox);

            Label labelAbout = new Label();
            labelAbout.Text = "Приложение «Мои заметки»\n\n" + "Создано: 02.12.2026.\n" + "Последнее обновление: 02.12.2026.\n" +"Создатель: Медвецкая М.Д.";
            labelAbout.Dock = DockStyle.Fill;
            labelAbout.TextAlign = ContentAlignment.MiddleCenter;
            labelAbout.Font = new Font("Calibri", 15);

            pageAbout.Controls.Add(labelAbout);

            tabControl.TabPages.Add(pageNotes);
            tabControl.TabPages.Add(pageAbout);

            split.Panel2.Controls.Add(tabControl);

            this.Controls.Add(split);
            this.Controls.Add(panelBottom);
            this.Controls.Add(panelTop);

            listBox.SelectedIndexChanged += (sender, e) =>
            {
                if (listBox.SelectedItem != null)
                {
                    if (listBox.SelectedItem.ToString() == "Покупки")
                    {
                        textBox.Text = pokypki;
                    }
                    else if (listBox.SelectedItem.ToString() == "Учёба")
                    {
                        textBox.Text = ycheba;
                    }
                    else if (listBox.SelectedItem.ToString() == "Идеи")
                    {
                        textBox.Text = idei;
                    }

                    labelStatus.Text = "Выбрана заметка: " +
                        listBox.SelectedItem.ToString();
                }
            };
            buttonSave.Click += (sender, e) =>
            {
                if (listBox.SelectedItem != null)
                {
                    if (listBox.SelectedItem.ToString() == "Покупки")
                    {
                        pokypki = textBox.Text;
                    }
                    else if (listBox.SelectedItem.ToString() == "Учёба")
                    {
                        ycheba = textBox.Text;
                    }
                    else if (listBox.SelectedItem.ToString() == "Идеи")
                    {
                        idei = textBox.Text;
                    }

                    labelStatus.Text = "Заметка сохранена";
                }
                else
                {
                    labelStatus.Text = "Выберите заметку";
                }
            };
            buttonClear.Click += (sender, e) =>
            {
                if (listBox.SelectedItem != null)
                {
                    if (listBox.SelectedItem.ToString() == "Покупки")
                    {
                        pokypki = "";
                    }
                    else if (listBox.SelectedItem.ToString() == "Учёба")
                    {
                        ycheba = "";
                    }
                    else if (listBox.SelectedItem.ToString() == "Идеи")
                    {
                        idei = "";
                    }

                    textBox.Clear();
                    labelStatus.Text = "Заметка очищена";
                }
                else
                {
                    labelStatus.Text = "Выберите заметку";
                }
            };

        }
    }
}
    
