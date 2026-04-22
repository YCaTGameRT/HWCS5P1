using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HWCS5P1 {
    static class Admission {
        private static double _passScore = 4.5;

        public static bool IsPass(Applicant ap) {
            if (ap.AverageCertificateScore >= _passScore) {
                return true;
            }
            else {
                return false;
            }
        }
    }
}
