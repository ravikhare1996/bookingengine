using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ALNASA.PORTAL.Common
{
    public class ArabicLetterEncoder
    {
        //defining the Unicode Letters
        string[] alfmd = { "ﺁ", "ﺁ", "ﺂ", "ﺂ" };
        string[] alfhz = { "ﺃ", "ﺃ", "ﺄ", "ﺄ"};
        string[] wowhz = { "ﺅ", "ﺅ", "ﺆ", "ﺆ"};
        string[] alfxr = { "ﺇ", "ﺇ", "ﺈ", "ﺈ"};
        string[] hamzk = {"ﺉ", "ﺋ", "ﺌ", "ﺊ"};
        string[] alfff = {"ﺍ", "ﺍ", "ﺎ", "ﺎ"};
        string[] baaaa = {"ﺏ", "ﺑ", "ﺒ", "ﺐ"};
        string[] tamrb = {"ﺓ", "ﺓ", "ﺔ", "ﺔ"};
        string[] taaaa = {"ﺕ", "ﺗ", "ﺘ", "ﺖ"};
        string[] thaaa = {"ﺙ", "ﺛ", "ﺜ", "ﺚ"};
        string[] geeem = {"ﺝ", "ﺟ", "ﺠ", "ﺞ"};
        string[] haaaa = {"ﺡ", "ﺣ", "ﺤ", "ﺢ"};
        string[] khaaa = {"ﺥ", "ﺧ", "ﺨ", "ﺦ"};
        string[] daaal = {"ﺩ", "ﺩ", "ﺪ", "ﺪ"};
        string[] thaal = {"ﺫ", "ﺫ", "ﺬ", "ﺬ"};
        string[] raaaa = {"ﺭ", "ﺭ", "ﺮ", "ﺮ"};
        string[] zaaai = {"ﺯ", "ﺯ", "ﺰ", "ﺰ"};
        string[] seeen = {"ﺱ", "ﺳ", "ﺴ", "ﺲ"};
        string[] sheen = {"ﺵ", "ﺷ", "ﺸ", "ﺶ"};
        string[] saaad = {"ﺹ", "ﺻ", "ﺼ", "ﺺ"};
        string[] daaad = {"ﺽ", "ﺿ", "ﻀ", "ﺾ"};
        string[] taaah = {"ﻁ", "ﻃ", "ﻄ", "ﻂ"};
        string[] daaah = {"ﻅ", "ﻇ", "ﻈ", "ﻆ"};
        string[] aayen = {"ﻉ", "ﻋ", "ﻌ", "ﻊ"};
        string[] gayen = {"ﻍ", "ﻏ", "ﻐ", "ﻎ"};
        string[] faaaa = {"ﻑ", "ﻓ", "ﻔ", "ﻒ"};
        string[] qaaaf = {"ﻕ", "ﻗ", "ﻘ", "ﻖ"};
        string[] kaaaf = {"ﻙ", "ﻛ", "ﻜ", "ﻚ"};
        string[] laaam = {"ﻝ", "ﻟ", "ﻠ", "ﻞ"};
        string[] meeem = {"ﻡ", "ﻣ", "ﻤ", "ﻢ"};
        string[] nooon = {"ﻥ", "ﻧ", "ﻨ", "ﻦ"};
        string[] hhhhh = {"ﻩ", "ﻫ", "ﻬ", "ﻪ"};
        string[] wowww = {"ﻭ", "ﻭ", "ﻮ", "ﻮ"};
        string[] yaamd = {"ﻯ", "ﻯ", "ﻰ", "ﻰ"};
        string[] yaaaa = {"ﻱ", "ﻳ", "ﻴ", "ﻲ"};
        string[] laamd = {"ﻵ", "ﻵ", "ﻶ", "ﻶ"};
        string[] laahz = {"ﻷ", "ﻷ", "ﻸ", "ﻸ"};
        string[] laaxr = {"ﻹ", "ﻹ", "ﻺ", "ﻺ"};
        string[] laaaa = {"ﻻ", "ﻻ", "ﻼ", "ﻼ"};

        //defining variables
        string defLang = "arabic"; //set default language:	[arabic, english]
        int e_numbers = 0;      //enable/disable arabic numbers: [0, 1]
        string y = "";             //initialize global vars
        string old = "";
        string tstr = "";
        
        string numbs0 = "الارقام العربية غير مفعلة";
        string numbs1 = "الارقام العربية مفعلة";
        string numbers = "0123456789٠١٢٣٤٥٦٧٨٩";   //defining numbers
        string unicode = "ﺁﺁﺂﺂﺃﺃﺄﺄﺅﺅﺆﺆﺇﺇﺈﺈﺉﺋﺌﺊﺍﺍﺎﺎﺏﺑﺒﺐﺓﺓﺔﺔﺕﺗﺘﺖﺙﺛﺜﺚﺝﺟﺠﺞﺡﺣﺤﺢﺥﺧﺨﺦﺩﺩﺪﺪﺫﺫﺬﺬﺭﺭﺮﺮﺯﺯﺰﺰﺱﺳﺴﺲﺵﺷﺸﺶﺹﺻﺼﺺﺽﺿﻀﺾﻁﻃﻄﻂﻅﻇﻈﻆﻉﻋﻌﻊﻍﻏﻐﻎﻑﻓﻔﻒﻕﻗﻘﻖﻙﻛﻜﻚﻝﻟﻠﻞﻡﻣﻤﻢﻥﻧﻨﻦﻩﻫﻬﻪﻭﻭﻮﻮﻯﻯﻰﻰﻱﻳﻴﻲﻵﻵﻶﻶﻷﻷﻸﻸﻹﻹﻺﻺﻻﻻﻼﻼ";   //defining arabic unicode chars
        string left = "ـئظشسيبلتنمكطضصثقفغعهخحج";                  //defining letters that can connect from the left
        string right = "ـئؤرلالآىآةوزظشسيبللأاأتنمكطضصثقفغعهخحجدذلإإ"; //defining letters that can connect from the right
        string arabic = "ًٌٍَُِّْْئءؤرلاىةوزظشسيبلاتنمكطضصثقفغعهخحجدذْلآآلأأـلإإ،؟";   //defining all arabic letters + harakat + symbols
        string harakat = "ًٌٍَُِّْْ";          //defining the harakat
        string sym = @"ًٌٍَُِّـ.،؟ @#$%^&*-+|\/=~(){}ْ,";       //defining other symbols
        int g = 0;
        string outputString = "";
        char[] x;
        public string  ConvertToUnicodeChars(string inputString)     //the processing function
        {
            outputString = "";
            old = "";
            tstr = "";
            y = inputString;
            x = y.ToCharArray();
            int len = x.Length;
            if (e_numbers == 1) //if user choosed to show arabic numbers, then show them.
                for (g = 0; g < len; g++)
                {
                    if (x[g] == '0')
                        x[g] = '٠';
                    if (x[g] == '1')
                        x[g] = '١';
                    if (x[g] == '2')
                        x[g] = '٢';
                    if (x[g] == '3')
                        x[g] = '٣';
                    if (x[g] == '4')
                        x[g] = '٤';
                    if (x[g] == '5')
                        x[g] = '٥';
                    if (x[g] == '6')
                        x[g] = '٦';
                    if (x[g] == '7')
                        x[g] = '٧';
                    if (x[g] == '8')
                        x[g] = '٨';
                    if (x[g] == '9')
                        x[g] = '٩';
                    y = string.Join("", x);
                }
            int a = 0;
            int b = 0;
            int pos = 0;
            for (var g = 0; g < len; g++)       //process each letter, submit it to tests and then add it to the output string
            {           //ignoring the harakat
                b = 0;
                a = 0;
                while (harakat.IndexOf(x[g - b]) >= 0)
                    b = b + 1;
                while (harakat.IndexOf(x[g + a]) >= 0)
                    a = a + 1;
                if (g == 0) //determine the position of each letter
                {
                    if (right.IndexOf(x[a]) >= 0)
                        pos = 1;
                    else
                        pos = 0;
                }
                else if (g == (len - 1))
                {
                    if (left.IndexOf(x[len - b - 1]) >= 0)
                        pos = 3;
                    else
                        pos = 0;
                }
                else
                {
                    if ((left.IndexOf(x[(g - b)]) >= 0) && (right.IndexOf(x[(g + a)]) >= 0))
                        pos = 2;
                    else if ((left.IndexOf(x[(g - b)]) < 0) && (right.IndexOf(x[(g + a)]) < 0))
                        pos = 0;
                    else if ((left.IndexOf(x[(g - b)]) < 0) && (right.IndexOf(x[(g + a)]) >= 0))
                        pos = 1;
                    else if ((left.IndexOf(x[(g - b)]) >= 0) && (right.IndexOf(x[(g + a)]) < 0))
                        pos = 3;
                }
                if (x[g] == '{')       //dealing with parenthesis
                    outputString += "}" + outputString;
                else if (x[g] == '}')
                    outputString += '{' + outputString;
                else if (x[g] == '(')
                    outputString += ')' + outputString;
                else if (x[g] == ')')
                    outputString += '(' + outputString;
                else if (x[g] == 'ء')
                    outputString += 'ﺀ' + outputString;
                else if (x[g] == 'آ')       //dealing with letters, output each letter with its right position
                    outputString += alfmd[pos] + outputString;
                else if (x[g] == 'أ')
                    outputString += alfhz[pos] + outputString;
                else if (x[g] == 'ؤ')
                    outputString += wowhz[pos] + outputString;
                else if (x[g] == 'إ')
                    outputString += alfxr[pos] + outputString;
                else if (x[g] == 'ئ')
                    outputString += hamzk[pos] + outputString;
                else if (x[g] == 'ا')
                    outputString += alfff[pos] + outputString;
                else if (x[g] == 'ب')
                    outputString += baaaa[pos] + outputString;
                else if (x[g] == 'ة')
                    outputString += tamrb[pos] + outputString;
                else if (x[g] == 'ت')
                    outputString += taaaa[pos] + outputString;
                else if (x[g] == 'ث')
                    outputString += thaaa[pos] + outputString;
                else if (x[g] == 'ج')
                    outputString += geeem[pos] + outputString;
                else if (x[g] == 'ح')
                    outputString += haaaa[pos] + outputString;
                else if (x[g] == 'خ')
                    outputString += khaaa[pos] + outputString;
                else if (x[g] == 'د')
                    outputString += daaal[pos] + outputString;
                else if (x[g] == 'ذ')
                    outputString += thaal[pos] + outputString;
                else if (x[g] == 'ر')
                    outputString += raaaa[pos] + outputString;
                else if (x[g] == 'ز')
                    outputString += zaaai[pos] + outputString;
                else if (x[g] == 'س')
                    outputString += seeen[pos] + outputString;
                else if (x[g] == 'ش')
                    outputString += sheen[pos] + outputString;
                else if (x[g] == 'ص')
                    outputString += saaad[pos] + outputString;
                else if (x[g] == 'ض')
                    outputString += daaad[pos] + outputString;
                else if (x[g] == 'ط')
                    outputString += taaah[pos] + outputString;
                else if (x[g] == 'ظ')
                    outputString += daaah[pos] + outputString;
                else if (x[g] == 'ع')
                    outputString += aayen[pos] + outputString;
                else if (x[g] == 'غ')
                    outputString += gayen[pos] + outputString;
                else if (x[g] == 'ف')
                    outputString += faaaa[pos] + outputString;
                else if (x[g] == 'ق')
                    outputString += qaaaf[pos] + outputString;
                else if (x[g] == 'ك')
                    outputString += kaaaf[pos] + outputString;
                else if (x[g] == 'ل')
                {
                    g = g + 1;                      //dealing with la combination
                    if (x[g] == 'ا')
                        outputString += laaaa[pos] + outputString;
                    else if (x[g] == 'أ')
                        outputString += laahz[pos] + outputString;
                    else if (x[g] == 'إ')
                        outputString += laaxr[pos] + outputString;
                    else if (x[g] == 'آ')
                        outputString += laamd[pos] + outputString;
                    else
                    {
                        g = g - 1;
                        outputString += laaam[pos] + outputString;
                    }
                }
                else if (x[g] == 'م')
                    outputString += meeem[pos] + outputString;
                else if (x[g] == 'ن')
                    outputString += nooon[pos] + outputString;
                else if (x[g] == 'ه')
                    outputString += hhhhh[pos] + outputString;
                else if (x[g] == 'و')
                    outputString += wowww[pos] + outputString;
                else if (x[g] == 'ى')
                    outputString += yaamd[pos] + outputString;
                else if (x[g] == 'ي')
                    outputString += yaaaa[pos] + outputString;
                else if (x[g].ToString() == "لآ")
                    outputString += laamd[pos] + outputString;
                else if (x[g].ToString() == "لأ")
                    outputString += laahz[pos] + outputString;
                else if (x[g].ToString() == "لإ")
                    outputString += laaxr[pos] + outputString;
                else if (x[g].ToString() == "لا")
                    outputString += laaaa[pos] + outputString;
                else if (sym.IndexOf(x[g]) >= 0)        //if the char is a symbol, add it
                    outputString += x[g] + outputString;
                else if (unicode.IndexOf(x[g]) >= 0)    //if the char is an arabic reversed letter, reverse it back!
                    outputString += x[g] + outputString;
                else    //if the char is none of the above, then treat it as english text (dont reverse)
                    addEngChar(x[g], g);
            }
            //frm.outbox.value = old + frm.outbox.value;  //put together the old text and the last sentence
            return outputString;
        }

        private void addEngChar(char chr, int h)     //add english chars + numbers + symbols (as is)
        {
            x = y.ToCharArray();
            while ((arabic.IndexOf(x[h]) < 0) && (unicode.IndexOf(x[h]) < 0))   //&& (x[h] != null)     //if this is an english sentence, put it all in one string
            {
                tstr = tstr + x[h];
                h = h + 1;
                //if ((msie == 1) || (opera == 1))    //solving a ie/opera difference in javascript
                //{ ff = h + 1; }
                //else
                //{ ff = h; }
                //if (x[ff] == "\n")
                //    break;
            }
            char[] xstr = tstr.ToCharArray();
            int r = xstr.Length - 1;
            if ((r == 1) && (xstr[1] == ' '))       //make sure spaces between arabic and english text display properly
                tstr = " " + xstr[0];
            else
            {
                while (xstr[r] == ' ')
                {
                    tstr = ' ' + tstr.Substring(0, (tstr.Length - 1));
                    r = r - 1;
                }
            }
            outputString = tstr + outputString;     //put together the arabic text + the new english text
            tstr = "";
            g = h - 1;      //set the loop pointer to the first char after the english text.
        }

    }
}
