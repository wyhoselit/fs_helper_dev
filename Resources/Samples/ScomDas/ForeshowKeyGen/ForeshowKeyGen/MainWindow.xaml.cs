using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Reflection;
using System.Security.Cryptography;
using System.Globalization;


namespace ForeshowKeyGen
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void BtnGenerate_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(this.txtBoxMgName.Text))
            {
                MessageBox.Show("Please provide Management Group Name");
                return;
            }
            else
            {
                string strDate="";
                CultureInfo culture = new CultureInfo("en-US");

                if (this.radioBtnPermanent.IsChecked == true)
                    strDate = new DateTime(2032, 12, 31).ToUniversalTime().ToString("O", culture);
                else
                {
                    int days = 0;
                    if (this.radioBtn14.IsChecked == true)
                        days = 14;
                    else
                        days = 28;
                    strDate = DateTime.UtcNow.AddDays(days).ToString("O", culture);
                }
                string plainText = this.txtBoxMgName.Text + "|" +strDate;
                object[] attributes = Assembly.GetExecutingAssembly().GetCustomAttributes(typeof(AssemblyCopyrightAttribute), false);
                string entropy = "";
                if (attributes.Length > 0)
                    entropy = ((AssemblyCopyrightAttribute)attributes[0]).Copyright;
                //this.txtBoxKey.Text = Encrypt(plainText, entropy);
                this.txtBoxKey.Text = EncryptString(plainText, entropy); 
            }
        }



        public string Decrypt(string cipher, string entropy)
        {
            if (cipher == null) throw new ArgumentNullException("cipher");

            byte[] s_aditionalEntropy = Encoding.Unicode.GetBytes(entropy);
            //parse base64 string 
            byte[] data = Convert.FromBase64String(cipher);

            //decrypt data 
            byte[] decrypted = ProtectedData.Unprotect(data, s_aditionalEntropy, DataProtectionScope.LocalMachine);
            return Encoding.Unicode.GetString(decrypted);
        }

        public string Encrypt(string plainText, string entropy)
        {
            if (plainText == null) throw new ArgumentNullException("plainText");

            byte[] s_aditionalEntropy = Encoding.Unicode.GetBytes(entropy);

            //encrypt data 
            var data = Encoding.Unicode.GetBytes(plainText);
            byte[] encrypted = ProtectedData.Protect(data, s_aditionalEntropy, DataProtectionScope.LocalMachine);

            //return as base64 string 
            return Convert.ToBase64String(encrypted);
        }

        private void btnRestore_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(this.txtBoxKey.Text))
            {
                MessageBox.Show("Please provide key for restoring");
                return;
            }
            else
            {
                object[] attributes = Assembly.GetExecutingAssembly().GetCustomAttributes(typeof(AssemblyCopyrightAttribute), false);
                string entropy = "";
                if (attributes.Length > 0)
                    entropy = ((AssemblyCopyrightAttribute)attributes[0]).Copyright;
                //this.txtBoxCountersign.Text = Decrypt(this.txtBoxKey.Text, entropy);
                this.txtBoxCountersign.Text = DecryptString(this.txtBoxKey.Text, entropy);
            }
        }




        public static string EncryptString(string Message, string Passphrase)
        {
            byte[] Results;
            System.Text.UTF8Encoding UTF8 = new System.Text.UTF8Encoding();

            // Step 1. We hash the passphrase using MD5
            // We use the MD5 hash generator as the result is a 128 bit byte array
            // which is a valid length for the TripleDES encoder we use below

            MD5CryptoServiceProvider HashProvider = new MD5CryptoServiceProvider();
            byte[] TDESKey = HashProvider.ComputeHash(UTF8.GetBytes(Passphrase));

            // Step 2. Create a new TripleDESCryptoServiceProvider object
            TripleDESCryptoServiceProvider TDESAlgorithm = new TripleDESCryptoServiceProvider();

            // Step 3. Setup the encoder
            TDESAlgorithm.Key = TDESKey;
            TDESAlgorithm.Mode = CipherMode.ECB;
            TDESAlgorithm.Padding = PaddingMode.PKCS7;

            // Step 4. Convert the input string to a byte[]
            byte[] DataToEncrypt = UTF8.GetBytes(Message);

            // Step 5. Attempt to encrypt the string
            try
            {
                ICryptoTransform Encryptor = TDESAlgorithm.CreateEncryptor();
                Results = Encryptor.TransformFinalBlock(DataToEncrypt, 0, DataToEncrypt.Length);
                
            }
            finally
            {
                // Clear the TripleDes and Hashprovider services of any sensitive information
                TDESAlgorithm.Clear();
                HashProvider.Clear();
            }

            // Step 6. Return the encrypted string as a base64 encoded string
            return Convert.ToBase64String(Results);
        }
        public static string DecryptString(string Message, string Passphrase)
        {
            byte[] Results;
            System.Text.UTF8Encoding UTF8 = new System.Text.UTF8Encoding();

            // Step 1. We hash the passphrase using MD5
            // We use the MD5 hash generator as the result is a 128 bit byte array
            // which is a valid length for the TripleDES encoder we use below

            MD5CryptoServiceProvider HashProvider = new MD5CryptoServiceProvider();
            byte[] TDESKey = HashProvider.ComputeHash(UTF8.GetBytes(Passphrase));

            // Step 2. Create a new TripleDESCryptoServiceProvider object
            TripleDESCryptoServiceProvider TDESAlgorithm = new TripleDESCryptoServiceProvider();

            // Step 3. Setup the decoder
            TDESAlgorithm.Key = TDESKey;
            TDESAlgorithm.Mode = CipherMode.ECB;
            TDESAlgorithm.Padding = PaddingMode.PKCS7;

            try
            {

                // Step 4. Convert the input string to a byte[]
                byte[] DataToDecrypt = Convert.FromBase64String(Message);

                // Step 5. Attempt to decrypt the string

                ICryptoTransform Decryptor = TDESAlgorithm.CreateDecryptor();
                Results = Decryptor.TransformFinalBlock(DataToDecrypt, 0, DataToDecrypt.Length);


                // Step 6. Return the decrypted string in UTF8 format
                return UTF8.GetString(Results);
            }
            catch (Exception ex)
            {      
                return null;
            }
            finally
            {
                // Clear the TripleDes and Hashprovider services of any sensitive information
                TDESAlgorithm.Clear();
                HashProvider.Clear();
            }

        }



    }
}
