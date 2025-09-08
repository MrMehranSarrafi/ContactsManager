using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ContactsManager.Core.Enums
{

    public enum ContactType : byte
    {
        [Display(Name = "تلفن ثابت")]
        Landline = 1,

        [Display(Name = "تلفن همراه")]
        Mobile = 2
    }

}
