using System.Text;


namespace TO_IGOR;

public  class ISOEncoder: Encoder
{
      private readonly Encoding _enc = Encoding.GetEncoding(28592); // ISO-8859-2

        public string encode(byte[] binary) => _enc.GetString(binary);
}