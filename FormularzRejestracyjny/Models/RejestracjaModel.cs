using System.ComponentModel.DataAnnotations;

namespace FormularzRejestracyjny.Models
{
    public class RejestracjaModel
    {
        [Required(ErrorMessage = "Podaj imię")]
        [MinLength(2, ErrorMessage = "Imię musi mieć minimum 2 znaki")]
        public string Imie { get; set; }

        [Required(ErrorMessage = "Podaj nazwisko")]
        [MinLength(2, ErrorMessage = "Nazwisko musi mieć minimum 2 znaki")]
        public string Nazwisko { get; set; }

        [Required(ErrorMessage = "Podaj adres e-mail")]
        [EmailAddress(ErrorMessage = "Niepoprawny format adresu e-mail")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Podaj hasło")]
        [DataType(DataType.Password)]
        [MinLength(8, ErrorMessage = "Hasło musi mieć minimum 8 znaków")]
        [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d).+$",
            ErrorMessage = "Hasło musi zawierać małą literę, dużą literę i cyfrę")]
        public string Haslo { get; set; }

        [Required(ErrorMessage = "Potwierdź hasło")]
        [DataType(DataType.Password)]
        [Compare("Haslo", ErrorMessage = "Hasła muszą być takie same")]
        public string PotwierdzHaslo { get; set; }

        [Phone(ErrorMessage = "Niepoprawny numer telefonu")]
        public string Telefon { get; set; }

        [Required(ErrorMessage = "Podaj wiek")]
        [Range(10, 80, ErrorMessage = "Wiek musi być w zakresie 10–80")]
        public int? Wiek { get; set; }

        [Required(ErrorMessage = "Wybierz miasto")]
        public string Miasto { get; set; }
    }
}
