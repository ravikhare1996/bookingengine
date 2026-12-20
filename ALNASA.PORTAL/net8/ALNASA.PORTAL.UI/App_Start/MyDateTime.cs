using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Globalization;
using System.Threading;

namespace ALNASA.PORTAL.UI
{
    public  class MyDateTime
    {
        private static string _now = "";
        public static MyDateTime Now
        {
            get
            {
                string lang = "en";
                Thread.CurrentThread.CurrentCulture = CultureInfo.CreateSpecificCulture(lang);
                _now = DateTime.Now.ToString("dd/MM/yyyy");
                if (HttpContext.Current.Session ==null || HttpContext.Current.Session["lang"] == null) lang = "en";
                else lang = HttpContext.Current.Session["lang"].ToString();
                Thread.CurrentThread.CurrentCulture = CultureInfo.CreateSpecificCulture(lang);
                return new MyDateTime();
            }
        }

        public MyDateTime AddDays(int days)
        {
            string lang = "en";
            Thread.CurrentThread.CurrentCulture = CultureInfo.CreateSpecificCulture(lang);
            _now = DateTime.ParseExact(_now,format: "dd/MM/yyyy", provider: null).AddDays(days).ToString("dd/MM/yyyy");
            if (HttpContext.Current.Session == null || HttpContext.Current.Session["lang"] == null) lang = "en";
            else lang = HttpContext.Current.Session["lang"].ToString();
            if (lang == null) lang = "en";
            Thread.CurrentThread.CurrentCulture = CultureInfo.CreateSpecificCulture(lang);
            return new MyDateTime();
        }

        public int Day
        {
            get
            {
                int _Day = 0;
                string lang = "en";
                Thread.CurrentThread.CurrentCulture = CultureInfo.CreateSpecificCulture(lang);
                _Day = DateTime.Now.Day;
                if (HttpContext.Current.Session == null || HttpContext.Current.Session["lang"] == null) lang = "en";
                else lang = HttpContext.Current.Session["lang"].ToString();
                if (lang == null) lang = "en";
                Thread.CurrentThread.CurrentCulture = CultureInfo.CreateSpecificCulture(lang);
                return _Day;
            }
        }

        public int Month
        {
            get
            {
                int _Month = 0;
                string lang = "en";
                Thread.CurrentThread.CurrentCulture = CultureInfo.CreateSpecificCulture(lang);
                _Month = DateTime.Now.Month;
                if (HttpContext.Current.Session == null || HttpContext.Current.Session["lang"] == null) lang = "en";
                else lang = HttpContext.Current.Session["lang"].ToString();
                if (lang == null) lang = "en";
                Thread.CurrentThread.CurrentCulture = CultureInfo.CreateSpecificCulture(lang);
                return _Month;
            }
        }

        public int Year
        {
            get
            {
                int _Year = 0;
                string lang = "en";
                Thread.CurrentThread.CurrentCulture = CultureInfo.CreateSpecificCulture(lang);
                _Year = DateTime.Now.Year;
                if (HttpContext.Current.Session == null || HttpContext.Current.Session["lang"] == null) lang = "en";
                else lang = HttpContext.Current.Session["lang"].ToString();
                if (lang == null) lang = "en";
                Thread.CurrentThread.CurrentCulture = CultureInfo.CreateSpecificCulture(lang);
                return _Year;
            }
        }

        public static MyDateTime ParseExact(string date)
        {
                string lang = "en";
                Thread.CurrentThread.CurrentCulture = CultureInfo.CreateSpecificCulture(lang);
                _now = DateTime.ParseExact(date, format: "dd/MM/yyyy", provider: null).ToString("dd/MM/yyyy");
                if (HttpContext.Current.Session ==null || HttpContext.Current.Session["lang"] == null) lang = "en";
                else lang = HttpContext.Current.Session["lang"].ToString();
                if (lang == null) lang = "en";
                Thread.CurrentThread.CurrentCulture = CultureInfo.CreateSpecificCulture(lang);
                return new MyDateTime();
            
        }

        override
        public string ToString() {
            return _now;
        }

    }
}