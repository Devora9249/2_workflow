using System;
using System.Collections.Generic;

namespace _2_maf_workflow.Models
{
    // ייצוג המשרה במערכת לצורך בדיקת מילות המפתח והמספר
    public class JobPosition
    {
        public string JobNumber { get; set; } = string.Empty;
        public List<string> MandatoryKeywords { get; set; } = new List<string>();
    }

}