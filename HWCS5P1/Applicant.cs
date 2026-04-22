using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HWCS5P1 {
    class Applicant {
        private string _fullName, _dateOfSubmissionDocuments;
        private double _averageCertificateScore, _personalAchivementsScore;

        public Applicant(string fullName, double averageCertificateScore, double personalAchivementsScore, string dateOfSubmissionDocuments) {
            _fullName = fullName;
            _averageCertificateScore = averageCertificateScore;
            _personalAchivementsScore = personalAchivementsScore;
            _dateOfSubmissionDocuments = dateOfSubmissionDocuments;
        }

        public string FullName {
            get { return _fullName; }
        }
        public double AverageCertificateScore {
            get { return _averageCertificateScore; }
        }
        public double PersonalAchivementsScore {
            get { return _personalAchivementsScore; }
        }
        public string DateOfSubmissionDocuments {
            get { return _dateOfSubmissionDocuments; }
        }

        public static bool operator >(Applicant a1, Applicant a2) {
            if (a1._averageCertificateScore > a2._averageCertificateScore) {
                return true;
            }
            else if (a1._averageCertificateScore < a2._averageCertificateScore) {
                return false;
            }
            else {
                if (a1._personalAchivementsScore > a2._personalAchivementsScore) {
                    return true;
                }
                else {
                    return false;
                }
            }
        }

        public static bool operator <(Applicant a1, Applicant a2) {
            if (a1._averageCertificateScore < a2._averageCertificateScore) {
                return true;
            }
            else if (a1._averageCertificateScore > a2._averageCertificateScore) {
                return false;
            }
            else {
                if (a1._personalAchivementsScore < a2._personalAchivementsScore) {
                    return true;
                }
                else {
                    return false;
                }
            }
        }
    }
}
