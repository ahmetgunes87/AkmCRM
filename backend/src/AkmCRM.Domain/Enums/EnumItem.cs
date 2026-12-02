using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace AkmCRM.Domain.Enums
{
    public static class EnumItem
    {
        public enum PermitType
        {
            [Display(Name = "Yıllık İzin")]
            YillikIzin = 1,
            [Display(Name = "Askerlik İzni")]
            AskerlikIzni = 2,
            [Display(Name = "Babalık İzni")]
            BabalikIzni = 3,
            [Display(Name = "Doğum İzni")]
            DogumIzni = 4,
            [Display(Name = "Doğum Sonrası İzni")]
            DogumSonrasiIzni = 5,
            [Display(Name = "Evlilik İzni")]
            EvlilikIzni = 6,
            [Display(Name = "Hastalık İzni")]
            HastalıkIzni = 7,
            //[Display(Name = "İş Arama İzni")]
            //IsAramaIzni = 8,
            [Display(Name = "Mazeret İzni")]
            MazeretIzni = 9,
            [Display(Name = "Süt İzni")]
            SutIzni = 10,
            [Display(Name = "Ücretsiz İzin")]
            UcretsizIzın = 11,
            [Display(Name = "Vefat İzni")]
            VefatIzni = 12,
            //[Display(Name = "Yol İzni")]
            //YolIzni = 13,
            [Display(Name = "Raporlu")]
            Raporlu = 14
        }
        public enum TagColor
        {
            Bilinmiyor = 0, Sarı = 1, Kırmızı = 2, Mavi = 3, Yeşil = 4
        }
        public enum Cities
        {
            [Display(Name = "ADIYAMAN")]
            Adiyaman = 2,
            [Display(Name = "AFYONKARAHİSAR")]
            Afyonkarahisar = 3,
            [Display(Name = "AĞRI")]
            Agri = 4,
            [Display(Name = "ANTALYA")]
            Antalya = 8,
            [Display(Name = "AYDIN")]
            Aydin = 11,
            [Display(Name = "BATMAN")]
            Batman = 14,
            [Display(Name = "BURSA")]
            Bursa = 21,
            [Display(Name = "DENİZLİ")]
            Denizli = 25,
            [Display(Name = "GİRESUN")]
            Giresun = 34,
            [Display(Name = "GÜMÜŞHANE")]
            Gumushane = 35,
            [Display(Name = "İSTANBUL")]
            Istanbul = 40,
            [Display(Name = "İZMİR")]
            Izmir = 41,
            [Display(Name = "KIRKLARELİ")]
            Kırklareli = 49,
            [Display(Name = "KÜTAHYA")]
            Kutahya = 54,
            [Display(Name = "MALATYA")]
            Malatya = 55,
            [Display(Name = "MARDİN")]
            Mardin = 57,
            [Display(Name = "MUŞ")]
            Mus = 60,
            [Display(Name = "SİİRT")]
            Siirt = 68,
            [Display(Name = "TEKİRDAĞ")]
            Tekirdag = 73,
            [Display(Name = "TRABZON")]
            Trabzon = 75,
            [Display(Name = "VAN")]
            Van = 78
        }
        public static class CityIds
        {
            public static List<int> List => new List<int>
            {         
                (int)Cities.Adiyaman,
                (int)Cities.Afyonkarahisar,
                (int)Cities.Agri,
                (int)Cities.Antalya,
                (int)Cities.Aydin,
                (int)Cities.Batman,
                (int)Cities.Bursa,
                (int)Cities.Denizli,
                (int)Cities.Giresun,
                (int)Cities.Gumushane,
                (int)Cities.Istanbul,
                (int)Cities.Izmir,
                (int)Cities.Kırklareli,
                (int)Cities.Kutahya,
                (int)Cities.Malatya,
                (int)Cities.Mardin,
                (int)Cities.Mus,
                (int)Cities.Siirt,
                (int)Cities.Tekirdag,
                (int)Cities.Trabzon,
                (int)Cities.Van
            };
        }
        public enum CostType
        {
            [Display(Name = "Aidat")]
            Aidat = 1,
            [Display(Name = "Araç Bakım")]
            AracBakim = 2,
            [Display(Name = "Araç Yakıt")]
            AracYakit = 3,
            [Display(Name = "Araç Kira")]
            AracKira = 4,
            [Display(Name = "Demirbaş")]
            Demirbas = 5,
            [Display(Name = "Harcırah")]
            Harcirah = 6,
            [Display(Name = "İkram")]
            Ikram = 7,
            [Display(Name = "Kargo")]
            Kargo = 8,
            [Display(Name = "Konaklama")]
            Konaklama = 9,
            [Display(Name = "Muayene")]
            Muayene = 10,
            [Display(Name = "Ofis")]
            Ofis = 11,
            [Display(Name = "Seyahat")]
            Seyahat = 12,
            [Display(Name = "Yemek")]
            Yemek = 13
        }
        public enum VatRate
        {
            [Display(Name = "1%")]
            Bir = 1,
            [Display(Name = "8%")]
            Sekiz = 8,
            [Display(Name = "10%")]
            On = 10,
            [Display(Name = "18%")]
            OnSekiz = 18,
            [Display(Name = "20%")]
            Yirmi = 20
        }
        public enum Experience
        {
            [Display(Name = "Deneyimsiz")]
            Deneyimsiz = 0,
            [Display(Name = "0-1 Yıl")]
            SifirBir = 1,
            [Display(Name = "1-3 Yıl")]
            BirUc = 2,
            [Display(Name = "3-5 Yıl")]
            UcBes = 3,
            [Display(Name = "5-10 Yıl")]
            BesOn = 4,
            [Display(Name = "+10 Yıl")]
            OnArti = 5
        }
        public enum DataType
        {
            [Display(Name = "İl Tahsilat")]
            Il = 1,
            [Display(Name = "Elden Tahsilat")]
            Elden = 2
        }
        public enum Months
        {
            [Display(Name = "Ocak")]
            Ocak = 1,
            [Display(Name = "Şubat")]
            Subat = 2,
            [Display(Name = "Mart")]
            Mart = 3,
            [Display(Name = "Nisan")]
            Nisan = 4,
            [Display(Name = "Mayıs")]
            Mayıs = 5,
            [Display(Name = "Haziran")]
            Haziran = 6,
            [Display(Name = "Temmuz")]
            Temmuz = 7,
            [Display(Name = "Ağustos")]
            Agustos = 8,
            [Display(Name = "Eylül")]
            Eylul = 9,
            [Display(Name = "Ekim")]
            Ekim = 10,
            [Display(Name = "Kasım")]
            Kasim = 11,
            [Display(Name = "Aralık")]
            Aralik = 12,
        }
        public enum PriorityLevel
        {
            [Display(Name = "Düşük")]
            Dusuk = 1,
            [Display(Name = "Orta")]
            Orta = 2,
            [Display(Name = "Yüksek")]
            Yuksek = 3
        }
        public enum TicketStatus
        {
            [Display(Name = "Açık")]
            Acik = 1,
            [Display(Name = "Tamamlandı")]
            Tamamlandi = 2
        }

        public enum PersonnelDocumentType
        {
            [Display(Name = "Nüfus cüzdanı fotokopisi")]
            Kimlik = 1,
            [Display(Name = "Vesikalık fotoğraf")]
            Fotograf = 2,
            [Display(Name = "İkametgâh belgesi")]
            Ikametgah = 3,
            [Display(Name = "Diploma")]
            Diploma = 4,
            [Display(Name = "Adli sicil kaydı")]
            AdliSicil = 5,
            [Display(Name = "İşe giriş sağlık raporu")]
            SaglikRaporu = 6,
            [Display(Name = "SGK işe giriş bildirgesi")]
            SgkGiris = 7,
            [Display(Name = "İş sözleşmesi")]
            IsSozlesmesi = 8,
            [Display(Name = "Askerlik durum belgesi")]
            Askerlik = 9,
            [Display(Name = "Sürücü belgesi")]
            Ehliyet = 10,
            [Display(Name = "İSG eğitim sertifikası")]
            IsgEgitim = 11,
            [Display(Name = "Mesleki yeterlilik belgesi")]
            MeslekiYeterlilik = 12,
            [Display(Name = "Periyodik sağlık muayenesi")]
            PeriyodikMuayene = 13,
            [Display(Name = "Zimmet tutanağı")]
            Zimmet = 14,
            [Display(Name = "SGK işten ayrılış bildirgesi")]
            SgkCikis = 15,
            [Display(Name = "Diğer")]
            Diger = 99
        }

        public static string GetDisplayName(this Enum enumValue)
        {
            return enumValue.GetType()
                            .GetMember(enumValue.ToString())
                            .First()
                            .GetCustomAttribute<DisplayAttribute>()
                            ?.GetName() ?? enumValue.ToString();
        }
    }
}
