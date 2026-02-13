namespace OPP_WinFormsApp1_12
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                // รับค่าจาก TextBox
                double quantity = Convert.ToDouble(textBox1.Text);
                double price = Convert.ToDouble(textBox2.Text);

                // คำนวณราคารวม
                double total = quantity * price;

                // คำนวณส่วนลด 5%
                double discount = total * 0.05;

                // ราคาสุทธิหลังหักส่วนลด
                double finalPrice = total - discount;

                // แสดงผลลัพธ์
                textBox3.Text = total.ToString("0.00");      // ราคารวม
                textBox4.Text = discount.ToString("0.00");   // ส่วนลด
                textBox5.Text = finalPrice.ToString("0.00"); // ราคาสุทธิ
            }
            catch
            {
                MessageBox.Show("กรุณากรอกตัวเลขให้ถูกต้อง");
            }
        }


    }
    }



