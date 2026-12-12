using System.Globalization;
using System.Text;

namespace Hpdi.VssPhysicalLib
{
    /// <summary>
    /// Provides the system ANSI encoding that Encoding.Default represented on .NET Framework.
    /// </summary>
    public static class SystemEncoding
    {
        static SystemEncoding()
        {
            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        }

        public static Encoding Default
        {
            get
            {
                var codePage = CultureInfo.CurrentCulture.TextInfo.ANSICodePage;
                return codePage > 0 ? Encoding.GetEncoding(codePage) : Encoding.UTF8;
            }
        }
    }
}
