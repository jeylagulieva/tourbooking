namespace Service.Helpers.Constants
{
    public static class ResponseMessage
    {
        // Ümumi
        public const string InvalidInput = "Yanlış format. Yenidən daxil edin.";
        public const string InvalidMenuChoice = "Yanlış seçim. Menyudakı rəqəmlərdən birini daxil edin.";
        public const string IdMustBePositive = "Id 0-dan böyük tam ədəd olmalıdır.";
        public const string InvalidDateFormat = "Tarix gg.aa.iiii formatında olmalıdır (məs. 25.06.2027).";
        public const string ListEmpty = "Siyahı boşdur.";
        public const string NoResult = "Uyğun nəticə tapılmadı.";
        public const string SearchTextRequired = "Axtarış mətni boş ola bilməz.";
        public const string TextTooLong = "Mətn 100 simvoldan uzun ola bilməz.";
        public const string CreateSuccess = "Uğurla yaradıldı.";
        public const string UpdateSuccess = "Uğurla yeniləndi.";
        public const string DeleteSuccess = "Uğurla silindi.";
        public const string TextMustContainLetter = "Mətndə ən azı bir hərf olmalıdır.";
        public const string NoChanges = "Heç bir dəyişiklik edilmədi.";
        public const string UnexpectedError = "Gözlənilməz xəta baş verdi. Yenidən cəhd edin.";
        public const string YesNoInvalid = "Yalnız b (bəli) və ya x (xeyr) daxil edin.";
        public const string DeleteCancelled = "Silmə ləğv edildi.";
        public const string ExitMessage = "Proqramdan çıxılır. Sağ olun!";

        // Filtr və sıralama
        public const string MinGreaterThanMax = "Minimum dəyər maksimumdan böyük ola bilməz.";
        public const string DateFromAfterTo = "Başlanğıc tarix son tarixdən sonra ola bilməz.";
        public const string InvalidSortChoice = "Sıralama üçün 1 (artan) və ya 2 (azalan) seçin.";
        public const string TopCountMustBePositive = "Say 0-dan böyük olmalıdır.";
        public const string FilterPriceNegative = "Qiymət mənfi ola bilməz.";

        // Tour
        public const string TourNotFound = "Tur tapılmadı.";
        public const string TourAlreadyExists = "Bu adda, bu istiqamətdə və bu tarixdə tur artıq mövcuddur.";
        public const string NameRequired = "Ad boş ola bilməz.";
        public const string DestinationRequired = "İstiqamət boş ola bilməz.";
        public const string NoToursCreateFirst = "Hələ heç bir tur yoxdur. Əvvəlcə tur yaradın.";
        public const string StartDateInPast = "Başlama tarixi keçmişdə ola bilməz.";
        public const string StartDateTooFar = "Başlama tarixi 5 ildən uzaq ola bilməz.";
        public const string PriceMustBePositive = "Qiymət 0-dan böyük olmalıdır.";
        public const string PriceTooManyDecimals = "Qiymətdə vergüldən sonra ən çox 2 rəqəm ola bilər.";
        public const string PriceTooHigh = "Qiymət 1 000 000-dan çox ola bilməz.";
        public const string CapacityMustBePositive = "Tutum 0-dan böyük olmalıdır.";
        public const string CapacityBelowBooked = "Tutum artıq rezerv olunmuş yerlərdən az ola bilməz.";
        public const string TourHasActiveBookings = "Bu turda aktiv rezervasiya var, istiqamət və tarix dəyişdirilə bilməz.";
        public const string DestinationHasDigits = "İstiqamətdə rəqəm ola bilməz.";
        public const string TourStartedCannotUpdate = "Bu tur artıq başlayıb, onu dəyişmək olmaz.";
        public const string TourBookingsWillBeDeleted = "Bu turun {0} rezervasiyası da silinəcək.";

        // Booking
        public const string BookingNotFound = "Rezervasiya tapılmadı.";
        public const string CustomerNameRequired = "Müştəri adı boş ola bilməz.";
        public const string CustomerNameHasDigits = "Müştəri adında rəqəm ola bilməz.";
        public const string SeatCountMustBePositive = "Yer sayı 0-dan böyük olmalıdır.";
        public const string NotEnoughSeats = "Kifayət qədər boş yer yoxdur.";
        public const string TourAlreadyStarted = "Bu tur artıq başlayıb, rezervasiya etmək olmaz.";
        public const string ActiveBookingExists = "Bu müştərinin bu turda artıq aktiv rezervasiyası var. Yer sayını dəyişmək üçün mövcud rezervasiyanı yeniləyin. (Update)";
        public const string BookingAlreadyCancelled = "Bu rezervasiya artıq ləğv olunub.";
        public const string CancelSuccess = "Rezervasiya ləğv olundu.";
        public const string NoBookingsYet = "Hələ heç bir rezervasiya yoxdur.";
        public const string NoAvailableTours = "Rezervasiya üçün uyğun tur yoxdur (hamısı başlayıb və ya doludur).";
        public const string CustomerNameInvalid = "Müştəri adında yalnız hərf, boşluq, defis (-) və apostrof (') ola bilər.";
        public const string CancelledBookingCannotBeUpdated = "Ləğv olunmuş rezervasiyanı dəyişmək olmaz.";
        public const string BookingTourStarted = "Tur artıq başlayıb, bu rezervasiyanı dəyişmək və ya ləğv etmək olmaz.";
        public const string CustomerNameEdges = "Ad hərflə başlamalı və bitməlidir, defis və ya apostrof ardıcıl təkrarlana bilməz.";
        public const string NoBookingsForTour = "Bu turun hələ rezervasiyası yoxdur.";

        // User (Login / Register)
        public const string FullNameRequired = "Ad və soyad boş ola bilməz.";
        public const string FullNameTwoParts = "Ad və soyad daxil edin (ən azı iki hissə).";
        public const string FullNameInvalid = "Ad və soyadda yalnız hərf, defis (-) və apostrof (') ola bilər, rəqəm olmaz.";
        public const string EmailRequired = "E-poçt boş ola bilməz.";
        public const string EmailInvalid = "E-poçt formatı yanlışdır (məs. ad@mail.com).";
        public const string EmailAlreadyExists = "Bu e-poçt ilə artıq qeydiyyat var.";
        public const string PasswordRequired = "Şifrə boş ola bilməz.";
        public const string PasswordWeak = "Şifrə ən az 8 simvol olmalı, böyük hərf, kiçik hərf, rəqəm və xüsusi simvol daxil etməlidir.";
        public const string ConfirmPasswordRequired = "Şifrənin təkrarı boş ola bilməz.";
        public const string PasswordsDoNotMatch = "Şifrələr uyğun gəlmir.";
        public const string LoginFailed = "E-poçt və ya şifrə yanlışdır";
        public const string RegisterFirst = "Hesabınız yoxdursa, əvvəlcə qeydiyyatdan keçin.";
        public const string RegisterSuccess = "Qeydiyyat uğurla tamamlandı.";
        public const string LoginSuccess = "Sistemə uğurla daxil oldunuz.";
        public const string LogoutSuccess = "Sistemdən çıxdınız.";
    }
}
