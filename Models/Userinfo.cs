using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace MeetingApp.Models
{
    public class Userinfo
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Lütfen adınızı giriniz")]
        public string? Name { get; set; }
        [Required(ErrorMessage = "Lütfen email adresinizi giriniz")]
        [EmailAddress(ErrorMessage = "Lütfen geçerli bir email adresi giriniz")]
        public string? Email { get; set; }
        [Required(ErrorMessage = "Lütfen telefon numaranızı giriniz")]
        [Phone(ErrorMessage = "Lütfen geçerli bir telefon numarası giriniz")]
        public string? Phone { get; set; }
        [Required(ErrorMessage = "Lütfen katılım durumunuzu belirtiniz")]
        public bool? WillAttend { get; set; }
    }
}