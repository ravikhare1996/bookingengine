using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Globalization;
using System.Threading;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System.IO;

namespace ALNASA.PORTAL.Common
{
    public class Settings
    {
        public static int contantNumber = 99999;

        public static string dateFormat = "dd/MM/yyyy";

        public static Random randomNumber = new Random(10000);

        public static string GetCurrentChatDate() {
            string day = DateTime.Now.Day < 10 ? "" + DateTime.Now.Day.ToString() : DateTime.Now.Day.ToString();
            string month = DateTime.Now.Month < 10 ? "" + DateTime.Now.Month.ToString() : DateTime.Now.Month.ToString();
            string hour = DateTime.Now.Hour < 10 ? "" + DateTime.Now.Hour.ToString() : DateTime.Now.Hour.ToString();
            string minute = DateTime.Now.Minute < 10 ? "" + DateTime.Now.Minute.ToString() : DateTime.Now.Minute.ToString();
            string second = DateTime.Now.Second < 10 ? "" + DateTime.Now.Second.ToString() : DateTime.Now.Second.ToString();
            return day + "/" + month + "/" + DateTime.Now.Year + " " + hour + ":" + minute + ":" + second;
        }

        public static string ConvertTo2DecimalPlaces(string value)
        {
            string returnValue = "";
            try
            {
                if (value == null || value.Trim() == "")
                {
                    returnValue = "";
                }
                else
                {
                    
                    if (value.Split('.').Length > 1)
                    {
                        returnValue = value.Split('.')[0]+ "." + Convert.ToString(value.Split('.')[1]+ "00").Substring(0, 2);
                    }
                    else
                    {
                        returnValue = value.Split('.')[0] + ".00";
                    }
                }
            }
            catch (Exception ex) {
                returnValue = value;
            }
            return returnValue;
        }

        public static string FormatDate(string date)
        {
            string strDate = date.Split(' ')[0];
            string[] dateParam = strDate.Split('/');
            return dateParam[1] + "/" + dateParam[0] + "/" + dateParam[2] + (date.Split(' ')[0].Length > 1 ? " " + date.Split(' ')[1] : "");
        }

        public static void ChangeCulture(string lang)
        {
            var cultureInfo = new CultureInfo(lang);
            Thread.CurrentThread.CurrentUICulture = cultureInfo;
            Thread.CurrentThread.CurrentCulture = CultureInfo.CreateSpecificCulture(cultureInfo.Name);
        }

            public static string ConvertToCurrency(string number)
            {
                string fare = number;
                decimal parsed = decimal.Parse(fare, CultureInfo.InvariantCulture);
                CultureInfo hindi = new CultureInfo("en-us");
                // string text = string.Format(hindi, "{0:c}", parsed);if you want <b>Rs 77,43,450.00</b>
                string text = string.Format(hindi, "{0:N}", parsed); //if you want <b>77,43,450.00</b>
                return text;
            }

        public static string GetUniqueRandomNumber()
        {
            string randomNumber = "";
            randomNumber += DateTime.Now.Day.ToString().Length < 2 ? "0" + DateTime.Now.Day : DateTime.Now.Day.ToString();
            randomNumber += DateTime.Now.Month.ToString().Length < 2 ? "0" + DateTime.Now.Month : DateTime.Now.Month.ToString();
            randomNumber += DateTime.Now.Year;
            randomNumber += DateTime.Now.Hour.ToString().Length < 2 ? "0" + DateTime.Now.Hour : DateTime.Now.Hour.ToString();
            randomNumber += DateTime.Now.Minute.ToString().Length < 2 ? "0" + DateTime.Now.Minute : DateTime.Now.Minute.ToString();
            randomNumber += DateTime.Now.Second.ToString().Length < 2 ? "0" + DateTime.Now.Second : DateTime.Now.Second.ToString();
            randomNumber += DateTime.Now.Millisecond.ToString();

            return randomNumber;
        }

        public static void GetAllFiles(string path,ref List<FileInfo> files)
        {
            DirectoryInfo dirInfo = new DirectoryInfo(path);
            foreach (FileInfo file in dirInfo.GetFiles())
            {
                files.Add(file);
            }
            foreach (DirectoryInfo dir in dirInfo.GetDirectories())
            {
                GetAllFiles(dir.FullName, ref files);
            }
        }
        
    }
}
