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
        public enum Municipality
        {

            [Display(Name = "Besni Belediyesi")]
            Besni = 16,
            [Display(Name = "Çelikhan Belediyesi")]
            Celikhan = 17,
            [Display(Name = "Gerger Belediyesi")]
            Gerger = 18,
            [Display(Name = "Gölbaşı Belediyesi")]
            Golbasi = 19,
            [Display(Name = "Adıyaman Belediyesi")]
            Adiyaman = 923,
            [Display(Name = "Samsat Belediyesi")]
            Samsat = 21,
            [Display(Name = "Sincik Belediyesi")]
            Sincik = 22,
            [Display(Name = "Tut Belediyesi")]
            Tut = 23,
            [Display(Name = "Başmakçı Belediyesi")]
            Basmakci = 24,
            [Display(Name = "Dazkırı Belediyesi")]
            Dazkiri = 29,
            [Display(Name = "Emirdağ Belediyesi")]
            Emirdag = 31,
            [Display(Name = "Evciler Belediyesi")]
            Evciler = 32,
            [Display(Name = "İhsaniye Belediyesi")]
            İhsaniye = 34,
            [Display(Name = "Sandıklı Belediyesi")]
            Sandikli = 37,
            [Display(Name = "Sultandağı Belediyesi")]
            Sultandagi = 39,
            [Display(Name = "Şuhut Belediyesi")]
            Suhut = 40,
            [Display(Name = "Diyadin Belediyesi")]
            Diyadin = 41,
            [Display(Name = "Eleşkirt Belediyesi")]
            Eleskirt = 43,            
            [Display(Name = "Ağrı Belediyesi")]
            Agri = 925,
            [Display(Name = "Patnos Belediyesi")]
            iptalPatnos = 45,
            [Display(Name = "Taşlıçay Belediyesi")]
            Taslicay = 46,
            [Display(Name = "Aksu Belediyesi")]
            Aksu = 80,
            [Display(Name = "Demre Belediyesi")]
            Demre = 82,
            [Display(Name = "Elmalı Belediyesi")]
            Elmali = 84,
            [Display(Name = "Kaş Belediyesi")]
            Kas = 89,
            [Display(Name = "Kemer Belediyesi")]
            Kemer = 90,
            [Display(Name = "Kumluca Belediyesi")]
            Kumluca = 94,
            [Display(Name = "Germencik Belediyesi")]
            Germencik = 111,
            [Display(Name = "Köşk Belediyesi")]
            Kosk = 116,
            [Display(Name = "Söke Belediyesi")]
            Soke = 120,
            [Display(Name = "Hasankeyf Belediyesi")]
            Hasankeyf = 877,
            [Display(Name = "Batman Belediyesi")]
            Batman = 931,
            [Display(Name = "Gürsu Belediyesi")]
            Gursu = 183,
            [Display(Name = "Honaz Belediyesi")]
            Honaz = 245,
            [Display(Name = "Tavas Belediyesi")]
            Tavas = 251,
            [Display(Name = "Eynesil Belediyesi")]
            Eynesil = 345,
            [Display(Name = "Kelkit Belediyesi")]
            Kelkit = 353,
            [Display(Name = "Köse Belediyesi")]
            Kose = 354,
            [Display(Name = "Kürtün Belediyesi")]
            Kurtun = 355,
            [Display(Name = "Gümüşhane Belediyesi")]
            Gumushane = 946,
            [Display(Name = "Şiran Belediyesi")]
            Siran = 356,
            [Display(Name = "Torul Belediyesi")]
            Torul = 357,
            [Display(Name = "Bahçelievler Belediyesi")]
            iptalBahcelievler = 407,
            [Display(Name = "Şişli Belediyesi")]
            Sisli = 436,
            [Display(Name = "Karşıyaka Belediyesi")]
            Karsiyaka = 457,
            [Display(Name = "Kırklareli Belediyesi")]
            Kirklareli = 955,
            [Display(Name = "Pınarhisar Belediyesi")]
            Pinarhisar = 518,
            [Display(Name = "Vize Belediyesi")]
            Vize = 519,
            [Display(Name = "Altıntaş Belediyesi")]
            Altintas = 569,
            [Display(Name = "Aslanapa Belediyesi")]
            Aslanapa = 570,
            [Display(Name = "Çavdarhisar Belediyesi")]
            Cavdarhisar = 571,
            [Display(Name = "Emet Belediyesi")]
            Emet = 574,
            [Display(Name = "Gediz Belediyesi")]
            Gediz = 575,
            [Display(Name = "Hisarcık Belediyesi")]
            Hisarcık = 576,
            [Display(Name = "Kütahya Belediyesi")]
            Kutahya = 958,
            [Display(Name = "Pazarlar Belediyesi")]
            Pazarlar = 577,
            [Display(Name = "Simav Belediyesi")]
            Simav = 578,
            [Display(Name = "Şaphane Belediyesi")]
            Saphane = 579,
            [Display(Name = "Doğanşehir Belediyesi")]
            Dogansehir = 586,
            [Display(Name = "Kızıltepe Belediyesi")]
            Kiziltepe = 625,
            [Display(Name = "Midyat Belediyesi")]
            Midyat = 627,
            [Display(Name = "Ömerli Belediyesi")]
            Omerli = 629,
            [Display(Name = "Savur Belediyesi")]
            Savur = 630,
            [Display(Name = "Yeşilli Belediyesi")]
            Yesilli = 631,
            [Display(Name = "Korkut Belediyesi")]
            Korkut = 647,
            [Display(Name = "Muş Belediyesi")]
            Mus = 959,
            [Display(Name = "Siirt Belediyesi")]
            Siirt = 964,
            [Display(Name = "Ergene Belediyesi")]
            Ergene = 757,
            [Display(Name = "Hayrabolu Belediyesi")]
            Hayrabolu = 758,
            [Display(Name = "Muratlı Belediyesi")]
            Muratli = 762,
            [Display(Name = "Süleymanpaşa Belediyesi")]
            Suleymanpasa = 764,
            [Display(Name = "Şarköy Belediyesi")]
            Sarkoy = 765,
            [Display(Name = "Araklı Belediyesi")]
            iptalArakli = 778,
            [Display(Name = "Arsin Belediyesi")]
            Arsin = 779,
            [Display(Name = "Beşikdüzü Belediyesi")]
            Besikduzu = 780,
            [Display(Name = "Çarşıbaşı Belediyesi")]
            Carsibasi = 781,
            [Display(Name = "Çaykara Belediyesi")]
            Caykara = 782,
            [Display(Name = "Hayrat Belediyesi")]
            Hayrat = 785,
            [Display(Name = "Maçka Belediyesi")]
            iptalMacka = 787,
            [Display(Name = "Of Belediyesi")]
            Of = 788,
            [Display(Name = "Sürmene Belediyesi")]
            Surmene = 790,
            [Display(Name = "Bahçesaray Belediyesi")]
            Bahcesaray = 820,
            [Display(Name = "Başkale Belediyesi")]
            Baskale = 821,
            [Display(Name = "Çaldıran Belediyesi")]
            Caldiran = 822,
            [Display(Name = "Çatak Belediyesi")]
            Catak = 823,
            [Display(Name = "Edremit Belediyesi")]
            iptalEdremit = 824,
            [Display(Name = "Erciş Belediyesi")]
            iptalErcis = 825,
            [Display(Name = "Gevaş Belediyesi")]
            iptalGevas = 826,
            [Display(Name = "Gürpınar Belediyesi")]
            Gurpinar = 827,
            [Display(Name = "Muradiye Belediyesi")]
            Muradiye = 829,
            [Display(Name = "Tuşba Belediyesi")]
            iptalTusba = 832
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
