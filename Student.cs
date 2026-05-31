using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using System.Threading.Tasks;
using System.IO;


namespace AiSecurityChatBot_pt2
{
    public class Student
    {

        //students first name
        public string StudentName {  get; set; } = string.Empty;

        //students surname

        public string StudentSurname { get; set; } = string.Empty;

        //student number

        public string StudentID { get; set; } = string.Empty;


        public string Mood { get; set; } = string.Empty;
        public string Purpose { get; set; } = string.Empty;
        public string About { get; set; } = string.Empty;

    }
}
