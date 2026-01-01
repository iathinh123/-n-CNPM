using System.Globalization;
using QLKS.Resources; // ← Đổi "QLKS" thành namespace thật của bạn nếu khác

namespace QLKS.Helpers // ← Đổi "QLKS" thành namespace gốc của dự án bạn
{
    public static class ResourceHelper
    {
        public static string Get(string key, CultureInfo culture = null)
        {
            if (culture == null)
                culture = System.Threading.Thread.CurrentThread.CurrentCulture;

            return HomeText.ResourceManager.GetString(key, culture);
        }
    }
}