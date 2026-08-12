using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using CalculateLybrari;

namespace Calculate
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private char _sing;
        public MainWindow()
        {
            InitializeComponent();
            operatorComboBox.Items.Add("+");
            operatorComboBox.Items.Add("-");
            operatorComboBox.Items.Add("*");
            operatorComboBox.Items.Add("/");
            operatorComboBox.SelectedIndex = 0;

            operatorComboBox.HorizontalContentAlignment = HorizontalAlignment.Center;
            operatorComboBox.VerticalContentAlignment = VerticalAlignment.Center;

            Style itemStyle = new Style(typeof(ComboBoxItem));
            itemStyle.Setters.Add(new Setter(ComboBoxItem.HorizontalContentAlignmentProperty, HorizontalAlignment.Center));
            operatorComboBox.ItemContainerStyle = itemStyle;

        }
        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            num1.Text = string.Empty;
            num2.Text = string.Empty;
            den1.Text = string.Empty;
            den2.Text = string.Empty;
            lblAnsNum.Content = string.Empty;
            lblAnsDen.Content = string.Empty;
        }

        private void operatorComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            string mathOperator = operatorComboBox.SelectedItem.ToString();
            if (mathOperator != null)
            {
                switch (mathOperator)
                {
                    case "+":
                        _sing = '+';
                        break;
                    case "-":
                        _sing = '-';
                        break;
                    case "*":
                        _sing = '*';
                        break;
                    case "/":
                        _sing = '/';
                        break;
                    default:
                        throw new InvalidOperationException("Select the sing");
                        break;


                }
            }
        }

        private void Button_Click_2(object sender, RoutedEventArgs e)
        {
            try
            {
                int upAbouve1 = int.Parse(num1.Text);
                int upAbouve2 = int.Parse(num2.Text);
                int down1 = int.Parse(den1.Text);
                int down2 = int.Parse(den2.Text);

                Fraction fract_1 = new Fraction(upAbouve1, down1);
                Fraction fract_2 = new Fraction(upAbouve2, down2);
                Fraction result;

                switch (_sing)
                {
                    case '+':
                        result = fract_1 + fract_2;
                        break;
                    case '-':
                        result = fract_2 - fract_1;
                        break;
                    case '*':
                        result = fract_2 * fract_1;
                        break;
                    case '/':
                        result = fract_2 / fract_1;
                        break;
                        default:
                            throw new InvalidOperationException("Invalide operator");
                        break;
                }
                result = result.Reduction();
                lblAnsNum.Content = result.Numerator;
                lblAnsDen.Content = result.Denominator;
            }
            catch (FormatException ex)
            {
                MessageBox.Show(ex.Message);
            }
            catch (DivideByZeroException ex) 
            {
                MessageBox.Show(ex.Message);
            }
            }
        }
    }