using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace PhilateCollect.Client.Wpf.Internals
{
    public class ToolsHelper
    {
        private string[] months = new string[] { "", "Jan", "Feb", "Mar", "Apr", "Maj", "Jun", "Jul", "Aug", "Sep", "Okt", "Nov", "Dec" };

        public long YearPart(long Issued)
        {
            long result = 0;
            var s = Issued.ToString();
            if (s.Length >= 4)
            {
                result = Convert.ToInt64(s.Substring(0, 4));
            }
            return result;
        }
        public void SafeAddingLine(List<string> Lines, string Line)
        {
            var param = Line.Split(':');
            if (param.Length == 0) return;
            string parameter = param[0];
            string? lineToRemove = null;
            foreach (var item in Lines)
            {
                if (item.StartsWith(parameter))
                {
                    lineToRemove = item;
                    break;
                }
            }
            if (lineToRemove != null)
            {
                Lines.Remove(lineToRemove);
            }
            Lines.Add(Line);
        }
        public string FormatStampNumber(string Number, string? Suffix)
        {
            string result = "";
            if (Number.Length == 1)
                result = "    " + Number;
            if (Number.Length == 2)
                result = "   " + Number;
            if (Number.Length == 3)
                result = "  " + Number;
            if (Number.Length == 4)
                result = " " + Number;
            if (Number.Length == 5)
                result = Number;
            if (Suffix != null)
                result += Suffix;
            else
                result += " ";
            return result;
        }
        public string ConvertIssuedToString(long Issued)
        {
            string result = "";
            var v = Issued.ToString();
            string year = v.Substring(0, 4);
            string month = "";
            string day = "";
            if (v.Length >= 6)
            {
                month = months[Convert.ToInt32( v.Substring(4, 2))];
            }
            if (v.Length >= 8)
            {
                day = Convert.ToInt32(v.Substring(6, 2)).ToString();
            }
            result = year + " " + month + " " + day;
            return result.Trim();
        }
        public long ConvertStringToIssued(string? Value)
        {
            long result = 0;
            if (Value != null)
            {
                var arrParts = Value.Split(" ", StringSplitOptions.RemoveEmptyEntries);
                if (arrParts.Length == 3)
                {
                    string m = arrParts[1].ToLower();
                    int year = Convert.ToInt32(arrParts[0]);
                    int day = Convert.ToInt32(arrParts[2]);
                    int month = 0;
                    for (int i = 0; i < months.Length; i++)
                    {
                        if (m.Equals(months[i].ToLower()))
                        {
                            month = i;
                            break;
                        }
                    }
                    result = Convert.ToInt64( string.Format("{0:0000}{1:00}{2:00}000000", year, month, day));
                }
            }
            return result;
        }
        public List<Entity.Category>? CategoryCountryFilter(Entity.PublicationCountry? Country)
        {
            List<Entity.Category>? result = null;
            if (App.DataShare.CategoryCollection != null)
            {
                result = App.DataShare.CategoryCollection;
                if (App.DataShare.PublicationCountryCategoryLinkCollection != null && App.AppShare.SelectedPublicationCountry != null)
                {
                    var links = App.DataShare.PublicationCountryCategoryLinkCollection.Where(x => x.PublicationCountryId == App.AppShare.SelectedPublicationCountry.Id).ToList();
                    if (links != null && links.Count > 0)
                    {
                        result = new();
                        foreach (var link in links)
                        {
                            var category = App.DataShare.CategoryCollection.FirstOrDefault(x => x.Id == link.CategoryId);
                            if (category != null)
                            {
                                result.Add(category);
                            }
                        }
                    }
                }
                if (App.DataShare.PublicationCountryCategoryLinkCollection != null && Country != null)
                {
                    var links = App.DataShare.PublicationCountryCategoryLinkCollection.Where(x => x.PublicationCountryId == Country.Id).ToList();
                    if (links != null && links.Count > 0)
                    {
                        result = new();
                        foreach (var link in links)
                        {
                            var category = App.DataShare.CategoryCollection.FirstOrDefault(x => x.Id == link.CategoryId);
                            if (category != null)
                            {
                                result.Add(category);
                            }
                        }
                    }
                }
            }
            if (result != null && result.Count > 0)
            {
                result = result.OrderBy(x => x.Value).ToList();
            }
            return result;
        }
        public List<Entity.Coin>? CoinCountryFilter(Entity.PublicationCountry? Country)
        {
            List<Entity.Coin>? result = null;
            if (App.DataShare.CoinCollection != null)
            {
                result = App.DataShare.CoinCollection;
                if (App.DataShare.PublicationCountryCoinLinkCollection != null && App.AppShare.SelectedPublicationCountry != null)
                {
                    var links = App.DataShare.PublicationCountryCoinLinkCollection.Where(x => x.PublicationCountryId == App.AppShare.SelectedPublicationCountry.Id).ToList();
                    if (links != null && links.Count > 0)
                    {
                        result = new();
                        foreach (var link in links)
                        {
                            var coin = App.DataShare.CoinCollection.FirstOrDefault(x => x.Id == link.CoinId);
                            if (coin != null)
                            {
                                result.Add(coin);
                            }
                        }
                    }
                }
                if (App.DataShare.PublicationCountryCoinLinkCollection != null && Country != null)
                {
                    var links = App.DataShare.PublicationCountryCoinLinkCollection.Where(x => x.PublicationCountryId == Country.Id).ToList();
                    if (links != null && links.Count > 0)
                    {
                        result = new();
                        foreach (var link in links)
                        {
                            var coin = App.DataShare.CoinCollection.FirstOrDefault(x => x.Id == link.CoinId);
                            if (coin != null)
                            {
                                result.Add(coin);
                            }
                        }
                    }
                }
            }
            if (result != null && result.Count > 0)
            {
                result = result.OrderBy(x => x.Value).ToList();
            }
            return result;
        }
        public byte[]? ConvertImageToByteArray(BitmapImage Image)
        {
            MemoryStream memoryStream = new MemoryStream();
            PngBitmapEncoder encoder = new PngBitmapEncoder();
            encoder.Frames.Add(BitmapFrame.Create(Image));
            encoder.Save(memoryStream);
            return memoryStream.ToArray();

        }
        public BitmapImage ConvertByteArrayToBitmapImage(Byte[] bytes)
        {
            var stream = new MemoryStream(bytes);
            stream.Seek(0, SeekOrigin.Begin);
            var image = new BitmapImage();
            image.BeginInit();
            image.StreamSource = stream;
            image.EndInit();
            return image;
        }
        public IEnumerable<T> FindVisualChildren<T>(DependencyObject depObj) where T : DependencyObject
        {
            if (depObj == null) yield break;

            for (int i = 0; i < VisualTreeHelper.GetChildrenCount(depObj); i++)
            {
                DependencyObject child = VisualTreeHelper.GetChild(depObj, i);

                if (child is T t)
                {
                    yield return t;
                }

                foreach (T childOfChild in FindVisualChildren<T>(child))
                {
                    yield return childOfChild;
                }
            }
        }
    }
}
