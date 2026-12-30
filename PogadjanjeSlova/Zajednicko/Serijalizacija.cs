using System.IO;
using System.Runtime.Serialization.Formatters.Binary;

namespace Zajednicko
{

    // Pretvara objekat u bajtove i nazad, kao u Vježbi 7.
    public static class Serijalizacija
    {
        public static byte[] UBajtove(object objekat)
        {
            using (MemoryStream ms = new MemoryStream())
            {
                BinaryFormatter bf = new BinaryFormatter();
                bf.Serialize(ms, objekat);
                return ms.ToArray();
            }
        }

        public static T IzBajtova<T>(byte[] podaci)
        {
            using (MemoryStream ms = new MemoryStream(podaci))
            {
                BinaryFormatter bf = new BinaryFormatter();
                return (T)bf.Deserialize(ms);
            }
        }
    }
}
