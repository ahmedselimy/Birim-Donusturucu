using System;

namespace OOP_2._Dönem_2._Ödev
{
    /****************************************************************************
    **					SAKARYA ÜNİVERSİTESİ
    **				BİLGİSAYAR VE BİLİŞİM BİLİMLERİ FAKÜLTESİ
    **				    BİLGİSAYAR MÜHENDİSLİĞİ BÖLÜMÜ
    **				   NESNEYE DAYALI PROGRAMLAMA DERSİ
    **					2014-2015 BAHAR DÖNEMİ
    **
    **				ÖDEV NUMARASI..........: 02
    **				ÖĞRENCİ ADI............: Ahmed Selim Yılmaz
    **				ÖĞRENCİ NUMARASI.......: B251210005
    **              DERSİN ALINDIĞI GRUP...: B Grubu
    ****************************************************************************/


    public static class BirimDonustur
    {
        // 1. Uzunluk Metotları
        public static double MetreKilometre(string olcu)
        {
            return Double.Parse(olcu) / 1000;
        }
        public static double KilometreMetre(string olcu)
        {
            return Double.Parse(olcu) * 1000;
        }

        public static double MetreSantimetre(string olcu)
        {
            return Double.Parse(olcu) * 100;
        }
        public static double SantimetreMetre(string olcu)
        {
            return Double.Parse(olcu) / 100;
        }

        public static double MetreMilimetre(string olcu)
        {
            return Double.Parse(olcu) * 1000;
        }
        public static double MilimetreMetre(string olcu)
        {
            return Double.Parse(olcu) / 1000;
        }
        public static double MetreFeet(string olcu)
        {
            return Double.Parse(olcu) * 3.28084;
        }
        public static double FeetMetre(string olcu)
        {
            return Double.Parse(olcu) / 3.28084;
        }
        public static double SantimetreInch(string olcu)
        {
            return Double.Parse(olcu) / 2.54;
        }
        public static double InchSantimetre(string olcu)
        {
            return Double.Parse(olcu) * 2.54;
        }
        public static double MetreYard(string olcu)
        {
            return Double.Parse(olcu) * 1.09361;
        }
        public static double YardMetre(string olcu)
        {
            return Double.Parse(olcu) / 1.09361;
        }
        public static double KilometreMile(string olcu)
        {
            return Double.Parse(olcu) / 1.60934;
        }
        public static double MileKilometre(string olcu)
        {
            return Double.Parse(olcu) * 1.60934;
        }

        // 2. Kütle Metotları
        public static double GramMiligram(string olcu)
        {
            return Double.Parse(olcu) * 1000;
        }
        public static double MiligramGram(string olcu)
        {
            return Double.Parse(olcu) / 1000;
        }
        public static double KilogramGram(string olcu)
        {
            return Double.Parse(olcu) * 1000;
        }
        public static double GramKilogram(string olcu)
        {
            return Double.Parse(olcu) / 1000;
        }

        public static double KilogramTon(string olcu)
        {
            return Double.Parse(olcu) / 1000;
        }
        public static double TonKilogram(string olcu)
        {
            return Double.Parse(olcu) * 1000;
        }
        public static double PoundKilogram(string olcu)
        {
            return Double.Parse(olcu) / 2.20462;
        }
        public static double KilogramPound(string olcu)
        {
            return Double.Parse(olcu) * 2.20462;
        }
        public static double OnsGram(string olcu)
        {
            return Double.Parse(olcu) * 28.3495;
        }
        public static double GramOns(string olcu)
        {
            return Double.Parse(olcu) / 28.3495;
        }

        // 3. Hafıza Metotları
        public static double BitByte(string olcu)
        {
            return Double.Parse(olcu) / 8;
        }
        public static double ByteBit(string olcu)
        {
            return Double.Parse(olcu) * 8;
        }
        public static double BaytKilobayt(string olcu)
        {
            return Double.Parse(olcu) / 1024;
        }
        public static double KilobaytBayt(string olcu)
        {
            return Double.Parse(olcu) * 1024;
        }

        public static double MegabaytGigabayt(string olcu)
        {
            return Double.Parse(olcu) / 1024;
        }
        public static double GigabaytMegabayt(string olcu)
        {
            return Double.Parse(olcu) * 1024;
        }
        public static double GigabaytTerabayt(string olcu)
        {
            return Double.Parse(olcu) / 1024;
        }
        public static double TerabaytGigabayt(string olcu)
        {
            return Double.Parse(olcu) * 1024;
        }

        // 4. Zaman Metotları
        public static double SaatDakika(string olcu)
        {
            return Double.Parse(olcu) * 60;
        }
        public static double DakikaSaat(string olcu)
        {
            return Double.Parse(olcu) / 60;
        }

        public static double DakikaSaniye(string olcu)
        {
            return Double.Parse(olcu) * 60;
        }
        public static double SaniyeDakika(string olcu)
        {
            return Double.Parse(olcu) / 60;
        }
        public static double SaatSaniye(string olcu)
        {
            return Double.Parse(olcu) * 3600;
        }
        public static double SaniyeSaat(string olcu)
        {
            return Double.Parse(olcu) / 3600;
        }
        public static double GunSaat(string olcu)
        {
            return Double.Parse(olcu) * 24;
        }
        public static double SaatGun(string olcu)
        {
            return Double.Parse(olcu) / 24;
        }
        public static double HaftaGun(string olcu)
        {
            return Double.Parse(olcu) * 7;
        }
        public static double GunHafta(string olcu)
        {
            return Double.Parse(olcu) / 7;
        }
        public static double AyGun(string olcu)
        {
            return Double.Parse(olcu) * 30;
        }
        public static double YilAy(string olcu)
        {
            return Double.Parse(olcu) * 12;
        }

        // 5. Termodinamik Metotları
        public static double DereceFahrenheit(string olcu)
        {
            return (Double.Parse(olcu) * 9 / 5) + 32;
        }
        public static double FahrenheitDerece(string olcu)
        {
            return (Double.Parse(olcu) - 32) * 5 / 9;
        }

        public static double DereceKelvin(string olcu)
        {
            return Double.Parse(olcu) + 273.15;
        }
        public static double KelvinDerece(string olcu)
        {
            return Double.Parse(olcu) - 273.15;
        }

        // 6. Hacim Metotları
        public static double LitreMililitre(string olcu)
        {
            return Double.Parse(olcu) * 1000;
        }
        public static double MililitreLitre(string olcu)
        {
            return Double.Parse(olcu) / 1000;
        }
        public static double LitreUSGalon(string olcu)
        {
            return Double.Parse(olcu) / 3.78541;
        }
        public static double USGalonLitre(string olcu)
        {
            return Double.Parse(olcu) * 3.78541;
        }
        public static double LitreUKGalon(string olcu)
        {
            return Double.Parse(olcu) / 4.54609;
        }
        public static double UKGalonLitre(string olcu)
        {
            return Double.Parse(olcu) * 4.54609;
        }
        public static double LitreM3(string olcu)
        {
            return Double.Parse(olcu) / 1000;
        }
        public static double M3Litre(string olcu)
        {
            return Double.Parse(olcu) * 1000;
        }

        // 7. Elektrik Metotları
        public static double AmperMiliamper(string olcu)
        {
            return Double.Parse(olcu) * 1000;
        }
        public static double MiliamperAmper(string olcu)
        {
            return Double.Parse(olcu) / 1000;
        }
        public static double VoltKilovolt(string olcu)
        {
            return Double.Parse(olcu) / 1000;
        }
        public static double KilovoltVolt(string olcu)
        {
            return Double.Parse(olcu) * 1000;
        }
        public static double VoltMilivolt(string olcu)
        {
            return Double.Parse(olcu) * 1000;
        }
        public static double MilivoltVolt(string olcu)
        {
            return Double.Parse(olcu) / 1000;
        }
        public static double WattKilowatt(string olcu)
        {
            return Double.Parse(olcu) / 1000;
        }
        public static double KilowattWatt(string olcu)
        {
            return Double.Parse(olcu) * 1000;
        }

        // 8. Isı Metotları
        public static double JouleKalori(string olcu)
        {
            return Double.Parse(olcu) / 4.184;
        }
        public static double KaloriJoule(string olcu)
        {
            return Double.Parse(olcu) * 4.184;
        }
        public static double KaloriKilokalori(string olcu)
        {
            return Double.Parse(olcu) / 1000;
        }
        public static double KilokaloriKalori(string olcu)
        {
            return Double.Parse(olcu) * 1000;
        }

        class TestBirimDonusturucu
        {
            static void Main()
            {
                Console.WriteLine("--- BİRİM DÖNÜŞTÜRÜCÜ ---");
                Console.WriteLine("1. Uzunluk İşlemleri");
                Console.WriteLine("2. Kütle İşlemleri");
                Console.WriteLine("3. Hafıza İşlemleri");
                Console.WriteLine("4. Zaman İşlemleri");
                Console.WriteLine("5. Sıcaklık İşlemleri");
                Console.WriteLine("6. Hacim İşlemleri");
                Console.WriteLine("7. Elektrik İşlemleri");
                Console.WriteLine("8. Isı İşlemleri");
                Console.Write("Lütfen bir kategori seçiniz: ");

                string anaKategoriSecimi = Console.ReadLine() ?? "";
                string altKategoriSecimi;
                double sonucDegeri = 0;

                // Alt menülerin sorulduğu alan
                switch (anaKategoriSecimi)
                {
                    case "1":
                        Console.WriteLine("\n-- Uzunluk İşlemleri --");
                        Console.WriteLine("1.  Metre -> Kilometre");
                        Console.WriteLine("2.  Kilometre -> Metre");
                        Console.WriteLine("3.  Metre -> Santimetre");
                        Console.WriteLine("4.  Santimetre -> Metre");
                        Console.WriteLine("5.  Metre -> Milimetre");
                        Console.WriteLine("6.  Milimetre -> Metre");
                        Console.WriteLine("7.  Metre -> Feet");
                        Console.WriteLine("8.  Feet -> Metre");
                        Console.WriteLine("9.  Santimetre -> Inc");
                        Console.WriteLine("10. Inc -> Santimetre");
                        Console.WriteLine("11. Metre -> Yard");
                        Console.WriteLine("12. Yard -> Metre");
                        Console.WriteLine("13. Kilometre -> Mil");
                        Console.WriteLine("14. Mil -> Kilometre");
                        Console.Write("Seçiminiz: ");
                        altKategoriSecimi = Console.ReadLine() ?? "";

                        Console.Write("Dönüştürülecek değeri giriniz: ");

                        // Alt menüden seçilen değere göre dönüşüm işlemleri
                        if (altKategoriSecimi == "1")
                        {
                            sonucDegeri = BirimDonustur.MetreKilometre(Console.ReadLine() ?? "");
                        }
                        else if (altKategoriSecimi == "2")
                        {
                            sonucDegeri = BirimDonustur.KilometreMetre(Console.ReadLine() ?? "");
                        }
                        else if (altKategoriSecimi == "3")
                        {
                            sonucDegeri = BirimDonustur.MetreSantimetre(Console.ReadLine() ?? "");
                        }
                        else if (altKategoriSecimi == "4")
                        {
                            sonucDegeri = BirimDonustur.SantimetreMetre(Console.ReadLine() ?? "");
                        }
                        else if (altKategoriSecimi == "5")
                        {
                            sonucDegeri = BirimDonustur.MetreMilimetre(Console.ReadLine() ?? "");
                        }
                        else if (altKategoriSecimi == "6")
                        {
                            sonucDegeri = BirimDonustur.MilimetreMetre(Console.ReadLine() ?? "");
                        }
                        else if (altKategoriSecimi == "7")
                        {
                            sonucDegeri = BirimDonustur.MetreFeet(Console.ReadLine() ?? "");
                        }
                        else if (altKategoriSecimi == "8")
                        {
                            sonucDegeri = BirimDonustur.FeetMetre(Console.ReadLine() ?? "");
                        }
                        else if (altKategoriSecimi == "9")
                        {
                            sonucDegeri = BirimDonustur.SantimetreInch(Console.ReadLine() ?? "");
                        }
                        else if (altKategoriSecimi == "10")
                        {
                            sonucDegeri = BirimDonustur.InchSantimetre(Console.ReadLine() ?? "");
                        }
                        else if (altKategoriSecimi == "11")
                        {
                            sonucDegeri = BirimDonustur.MetreYard(Console.ReadLine() ?? "");
                        }
                        else if (altKategoriSecimi == "12")
                        {
                            sonucDegeri = BirimDonustur.YardMetre(Console.ReadLine() ?? "");
                        }
                        else if (altKategoriSecimi == "13")
                        {
                            sonucDegeri = BirimDonustur.KilometreMile(Console.ReadLine() ?? "");
                        }
                        else if (altKategoriSecimi == "14")
                        {
                            sonucDegeri = BirimDonustur.MileKilometre(Console.ReadLine() ?? "");
                        }
                        else
                        {
                            Console.WriteLine("Hatalı alt seçim yaptınız.");
                        }

                        if (sonucDegeri != 0) Console.WriteLine("Sonuç: {0:F4}", sonucDegeri);
                        break;

                    case "2":
                        Console.WriteLine("\n-- Kütle İşlemleri --");
                        Console.WriteLine("1.  Kilogram -> Gram");
                        Console.WriteLine("2.  Gram -> Kilogram");
                        Console.WriteLine("3.  Kilogram -> Ton");
                        Console.WriteLine("4.  Ton -> Kilogram");
                        Console.WriteLine("5.  Gram -> Miligram");
                        Console.WriteLine("6.  Miligram -> Gram");
                        Console.WriteLine("7.  Kilogram -> Pound");
                        Console.WriteLine("8.  Pound -> Kilogram");
                        Console.WriteLine("9.  Ons -> Gram");
                        Console.WriteLine("10. Gram -> Ons");
                        Console.Write("Seçiminiz: ");
                        altKategoriSecimi = Console.ReadLine() ?? "";

                        Console.Write("Dönüştürülecek değeri giriniz: ");

                        // Alt menüden seçilen kütle dönüşüm yönüne göre hesaplama yapılıyor
                        if (altKategoriSecimi == "1")
                        {
                            sonucDegeri = BirimDonustur.KilogramGram(Console.ReadLine() ?? "");
                        }
                        else if (altKategoriSecimi == "2")
                        {
                            sonucDegeri = BirimDonustur.GramKilogram(Console.ReadLine() ?? "");
                        }
                        else if (altKategoriSecimi == "3")
                        {
                            sonucDegeri = BirimDonustur.KilogramTon(Console.ReadLine() ?? "");
                        }
                        else if (altKategoriSecimi == "4")
                        {
                            sonucDegeri = BirimDonustur.TonKilogram(Console.ReadLine() ?? "");
                        }
                        else if (altKategoriSecimi == "5")
                        {
                            sonucDegeri = BirimDonustur.GramMiligram(Console.ReadLine() ?? "");
                        }
                        else if (altKategoriSecimi == "6")
                        {
                            sonucDegeri = BirimDonustur.MiligramGram(Console.ReadLine() ?? "");
                        }
                        else if (altKategoriSecimi == "7")
                        {
                            sonucDegeri = BirimDonustur.KilogramPound(Console.ReadLine() ?? "");
                        }
                        else if (altKategoriSecimi == "8")
                        {
                            sonucDegeri = BirimDonustur.PoundKilogram(Console.ReadLine() ?? "");
                        }
                        else if (altKategoriSecimi == "9")
                        {
                            sonucDegeri = BirimDonustur.OnsGram(Console.ReadLine() ?? "");
                        }
                        else if (altKategoriSecimi == "10")
                        {
                            sonucDegeri = BirimDonustur.GramOns(Console.ReadLine() ?? "");
                        }
                        else
                        {
                            Console.WriteLine("Hatalı alt seçim yaptınız.");
                        }

                        if (sonucDegeri != 0) Console.WriteLine("Sonuç: {0:F4}", sonucDegeri);
                        break;

                    case "3":
                        Console.WriteLine("\n-- Hafıza İşlemleri --");
                        Console.WriteLine("1. Bit -> Byte");
                        Console.WriteLine("2. Byte -> Bit");
                        Console.WriteLine("3. Bayt -> Kilobayt");
                        Console.WriteLine("4. Kilobayt -> Bayt");
                        Console.WriteLine("5. Megabayt -> Gigabayt");
                        Console.WriteLine("6. Gigabayt -> Megabayt");
                        Console.WriteLine("7. Gigabayt -> Terabayt");
                        Console.WriteLine("8. Terabayt -> Gigabayt");
                        Console.Write("Seçiminiz: ");
                        altKategoriSecimi = Console.ReadLine() ?? "";

                        Console.Write("Dönüştürülecek değeri giriniz: ");

                        // Alt menüden seçilen hafıza dönüşüm yönüne göre hesaplama yapılıyor
                        if (altKategoriSecimi == "1")
                        {
                            sonucDegeri = BirimDonustur.BitByte(Console.ReadLine() ?? "");
                        }
                        else if (altKategoriSecimi == "2")
                        {
                            sonucDegeri = BirimDonustur.ByteBit(Console.ReadLine() ?? "");
                        }
                        else if (altKategoriSecimi == "3")
                        {
                            sonucDegeri = BirimDonustur.BaytKilobayt(Console.ReadLine() ?? "");
                        }
                        else if (altKategoriSecimi == "4")
                        {
                            sonucDegeri = BirimDonustur.KilobaytBayt(Console.ReadLine() ?? "");
                        }
                        else if (altKategoriSecimi == "5")
                        {
                            sonucDegeri = BirimDonustur.MegabaytGigabayt(Console.ReadLine() ?? "");
                        }
                        else if (altKategoriSecimi == "6")
                        {
                            sonucDegeri = BirimDonustur.GigabaytMegabayt(Console.ReadLine() ?? "");
                        }
                        else if (altKategoriSecimi == "7")
                        {
                            sonucDegeri = BirimDonustur.GigabaytTerabayt(Console.ReadLine() ?? "");
                        }
                        else if (altKategoriSecimi == "8")
                        {
                            sonucDegeri = BirimDonustur.TerabaytGigabayt(Console.ReadLine() ?? "");
                        }
                        else
                        {
                            Console.WriteLine("Hatalı alt seçim yaptınız.");
                        }

                        if (sonucDegeri != 0) Console.WriteLine("Sonuç: {0:F4}", sonucDegeri);
                        break;

                    case "4":
                        Console.WriteLine("\n-- Zaman İşlemleri --");
                        Console.WriteLine("1.  Saat -> Dakika");
                        Console.WriteLine("2.  Dakika -> Saat");
                        Console.WriteLine("3.  Dakika -> Saniye");
                        Console.WriteLine("4.  Saniye -> Dakika");
                        Console.WriteLine("5.  Saat -> Saniye");
                        Console.WriteLine("6.  Saniye -> Saat");
                        Console.WriteLine("7.  Gün -> Saat");
                        Console.WriteLine("8.  Saat -> Gün");
                        Console.WriteLine("9.  Hafta -> Gün");
                        Console.WriteLine("10. Gün -> Hafta");
                        Console.WriteLine("11. Ay -> Gün");
                        Console.WriteLine("12. Yıl -> Ay");
                        Console.Write("Seçiminiz: ");
                        altKategoriSecimi = Console.ReadLine() ?? "";

                        Console.Write("Dönüştürülecek değeri giriniz: ");

                        // Alt menüden seçilen zaman dönüşüm yönüne göre hesaplama yapılıyor
                        if (altKategoriSecimi == "1")
                        {
                            sonucDegeri = BirimDonustur.SaatDakika(Console.ReadLine() ?? "");
                        }
                        else if (altKategoriSecimi == "2")
                        {
                            sonucDegeri = BirimDonustur.DakikaSaat(Console.ReadLine() ?? "");
                        }
                        else if (altKategoriSecimi == "3")
                        {
                            sonucDegeri = BirimDonustur.DakikaSaniye(Console.ReadLine() ?? "");
                        }
                        else if (altKategoriSecimi == "4")
                        {
                            sonucDegeri = BirimDonustur.SaniyeDakika(Console.ReadLine() ?? "");
                        }
                        else if (altKategoriSecimi == "5")
                        {
                            sonucDegeri = BirimDonustur.SaatSaniye(Console.ReadLine() ?? "");
                        }
                        else if (altKategoriSecimi == "6")
                        {
                            sonucDegeri = BirimDonustur.SaniyeSaat(Console.ReadLine() ?? "");
                        }
                        else if (altKategoriSecimi == "7")
                        {
                            sonucDegeri = BirimDonustur.GunSaat(Console.ReadLine() ?? "");
                        }
                        else if (altKategoriSecimi == "8")
                        {
                            sonucDegeri = BirimDonustur.SaatGun(Console.ReadLine() ?? "");
                        }
                        else if (altKategoriSecimi == "9")
                        {
                            sonucDegeri = BirimDonustur.HaftaGun(Console.ReadLine() ?? "");
                        }
                        else if (altKategoriSecimi == "10")
                        {
                            sonucDegeri = BirimDonustur.GunHafta(Console.ReadLine() ?? "");
                        }
                        else if (altKategoriSecimi == "11")
                        {
                            sonucDegeri = BirimDonustur.AyGun(Console.ReadLine() ?? "");
                        }
                        else if (altKategoriSecimi == "12")
                        {
                            sonucDegeri = BirimDonustur.YilAy(Console.ReadLine() ?? "");
                        }
                        else
                        {
                            Console.WriteLine("Hatalı alt seçim yaptınız.");
                        }

                        if (sonucDegeri != 0) Console.WriteLine("Sonuç: {0:F4}", sonucDegeri);
                        break;

                    case "5":
                        Console.WriteLine("\n-- Sıcaklık İşlemleri --");
                        Console.WriteLine("1. Derece -> Fahrenheit");
                        Console.WriteLine("2. Fahrenheit -> Derece");
                        Console.WriteLine("3. Derece -> Kelvin");
                        Console.WriteLine("4. Kelvin -> Derece");
                        Console.Write("Seçiminiz: ");
                        altKategoriSecimi = Console.ReadLine() ?? "";

                        Console.Write("Sıcaklık değerini giriniz: ");

                        // Alt menüden seçilen sıcaklık dönüşüm yönüne göre hesaplama yapılıyor
                        if (altKategoriSecimi == "1")
                        {
                            sonucDegeri = BirimDonustur.DereceFahrenheit(Console.ReadLine() ?? "");
                        }
                        else if (altKategoriSecimi == "2")
                        {
                            sonucDegeri = BirimDonustur.FahrenheitDerece(Console.ReadLine() ?? "");
                        }
                        else if (altKategoriSecimi == "3")
                        {
                            sonucDegeri = BirimDonustur.DereceKelvin(Console.ReadLine() ?? "");
                        }
                        else if (altKategoriSecimi == "4")
                        {
                            sonucDegeri = BirimDonustur.KelvinDerece(Console.ReadLine() ?? "");
                        }
                        else
                        {
                            Console.WriteLine("Hatalı alt seçim yaptınız.");
                        }

                        if (sonucDegeri != 0) Console.WriteLine("Sonuç: {0:F4}", sonucDegeri);
                        break;

                    case "6":
                        Console.WriteLine("\n-- Hacim İşlemleri --");
                        Console.WriteLine("1. Litre -> Mililitre");
                        Console.WriteLine("2. Mililitre -> Litre");
                        Console.WriteLine("3. Litre -> US Galon");
                        Console.WriteLine("4. US Galon -> Litre");
                        Console.WriteLine("5. Litre -> UK Galon");
                        Console.WriteLine("6. UK Galon -> Litre");
                        Console.WriteLine("7. Litre -> m³");
                        Console.WriteLine("8. m³ -> Litre");
                        Console.Write("Seçiminiz: ");
                        altKategoriSecimi = Console.ReadLine() ?? "";

                        Console.Write("Hacim değerini giriniz: ");

                        // Alt menüden seçilen hacim dönüşüm yönüne göre hesaplama yapılıyor
                        if (altKategoriSecimi == "1")
                        {
                            sonucDegeri = BirimDonustur.LitreMililitre(Console.ReadLine() ?? "");
                        }
                        else if (altKategoriSecimi == "2")
                        {
                            sonucDegeri = BirimDonustur.MililitreLitre(Console.ReadLine() ?? "");
                        }
                        else if (altKategoriSecimi == "3")
                        {
                            sonucDegeri = BirimDonustur.LitreUSGalon(Console.ReadLine() ?? "");
                        }
                        else if (altKategoriSecimi == "4")
                        {
                            sonucDegeri = BirimDonustur.USGalonLitre(Console.ReadLine() ?? "");
                        }
                        else if (altKategoriSecimi == "5")
                        {
                            sonucDegeri = BirimDonustur.LitreUKGalon(Console.ReadLine() ?? "");
                        }
                        else if (altKategoriSecimi == "6")
                        {
                            sonucDegeri = BirimDonustur.UKGalonLitre(Console.ReadLine() ?? "");
                        }
                        else if (altKategoriSecimi == "7")
                        {
                            sonucDegeri = BirimDonustur.LitreM3(Console.ReadLine() ?? "");
                        }
                        else if (altKategoriSecimi == "8")
                        {
                            sonucDegeri = BirimDonustur.M3Litre(Console.ReadLine() ?? "");
                        }
                        else
                        {
                            Console.WriteLine("Hatalı alt seçim yaptınız.");
                        }

                        if (sonucDegeri != 0) Console.WriteLine("Sonuç: {0:F4}", sonucDegeri);
                        break;

                    case "7":
                        Console.WriteLine("\n-- Elektrik İşlemleri --");
                        Console.WriteLine("1. Amper -> Miliamper");
                        Console.WriteLine("2. Miliamper -> Amper");
                        Console.WriteLine("3. Volt -> Kilovolt");
                        Console.WriteLine("4. Kilovolt -> Volt");
                        Console.WriteLine("5. Volt -> Milivolt");
                        Console.WriteLine("6. Milivolt -> Volt");
                        Console.WriteLine("7. Watt -> Kilowatt");
                        Console.WriteLine("8. Kilowatt -> Watt");
                        Console.Write("Seçiminiz: ");
                        altKategoriSecimi = Console.ReadLine() ?? "";

                        Console.Write("Elektrik değerini giriniz: ");

                        // Alt menüden seçilen elektrik dönüşüm yönüne göre hesaplama yapılıyor
                        if (altKategoriSecimi == "1")
                        {
                            sonucDegeri = BirimDonustur.AmperMiliamper(Console.ReadLine() ?? "");
                        }
                        else if (altKategoriSecimi == "2")
                        {
                            sonucDegeri = BirimDonustur.MiliamperAmper(Console.ReadLine() ?? "");
                        }
                        else if (altKategoriSecimi == "3")
                        {
                            sonucDegeri = BirimDonustur.VoltKilovolt(Console.ReadLine() ?? "");
                        }
                        else if (altKategoriSecimi == "4")
                        {
                            sonucDegeri = BirimDonustur.KilovoltVolt(Console.ReadLine() ?? "");
                        }
                        else if (altKategoriSecimi == "5")
                        {
                            sonucDegeri = BirimDonustur.VoltMilivolt(Console.ReadLine() ?? "");
                        }
                        else if (altKategoriSecimi == "6")
                        {
                            sonucDegeri = BirimDonustur.MilivoltVolt(Console.ReadLine() ?? "");
                        }
                        else if (altKategoriSecimi == "7")
                        {
                            sonucDegeri = BirimDonustur.WattKilowatt(Console.ReadLine() ?? "");
                        }
                        else if (altKategoriSecimi == "8")
                        {
                            sonucDegeri = BirimDonustur.KilowattWatt(Console.ReadLine() ?? "");
                        }
                        else
                        {
                            Console.WriteLine("Hatalı alt seçim yaptınız.");
                        }

                        if (sonucDegeri != 0) Console.WriteLine("Sonuç: {0:F4}", sonucDegeri);
                        break;

                    case "8":
                        Console.WriteLine("\n-- Isı İşlemleri --");
                        Console.WriteLine("1. Joule -> Kalori");
                        Console.WriteLine("2. Kalori -> Joule");
                        Console.WriteLine("3. Kalori -> Kilokalori");
                        Console.WriteLine("4. Kilokalori -> Kalori");
                        Console.Write("Seçiminiz: ");
                        altKategoriSecimi = Console.ReadLine() ?? "";

                        Console.Write("Enerji değerini giriniz: ");

                        // Alt menüden seçilen enerji dönüşüm yönüne göre hesaplama yapılıyor
                        if (altKategoriSecimi == "1")
                        {
                            sonucDegeri = BirimDonustur.JouleKalori(Console.ReadLine() ?? "");
                        }
                        else if (altKategoriSecimi == "2")
                        {
                            sonucDegeri = BirimDonustur.KaloriJoule(Console.ReadLine() ?? "");
                        }
                        else if (altKategoriSecimi == "3")
                        {
                            sonucDegeri = BirimDonustur.KaloriKilokalori(Console.ReadLine() ?? "");
                        }
                        else if (altKategoriSecimi == "4")
                        {
                            sonucDegeri = BirimDonustur.KilokaloriKalori(Console.ReadLine() ?? "");
                        }
                        else
                        {
                            Console.WriteLine("Hatalı alt seçim yaptınız.");
                        }

                        if (sonucDegeri != 0) Console.WriteLine("Sonuç: {0:F4}", sonucDegeri);
                        break;

                    default:
                        Console.WriteLine("Geçersiz bir ana kategori seçimi yaptınız.");
                        break;
                }

                Console.WriteLine("\nÇıkmak için herhangi bir tuşa basınız.");
                Console.ReadKey();
            }
        }
    }
}
