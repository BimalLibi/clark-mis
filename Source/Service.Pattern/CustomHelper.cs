using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Security.Claims;
using System.Web;

namespace ManufacturingInformationSystem.Helper
{
    public static class CustomHelper
    {
        public static DateTime AddWorkingDays(DateTime specificDate,
                                      int workingDaysToAdd)
        {
            int completeWeeks = workingDaysToAdd / 5;
            DateTime date = specificDate.AddDays(completeWeeks * 7);
            workingDaysToAdd = workingDaysToAdd % 5;
            for (int i = 0; i < workingDaysToAdd; i++)
            {
                date = date.AddDays(1);
                while (!IsWeekDay(date))
                {
                    date = date.AddDays(1);
                }
            }
            return date;
        }

        private static bool IsWeekDay(DateTime date)
        {
            DayOfWeek day = date.DayOfWeek;
            return day != DayOfWeek.Saturday && day != DayOfWeek.Sunday;
        }
    }

    public static class AndonIssueResponseTypeAppConstant
    {
        public static string ManualResponse = "ManualResponse";
        public static string CategoryChanged = "CategoryChanged";
        public static string IssueLevelOrCommentChanged = "IssueLevelOrCommentChanged";
        public static string ShiftEnd = "ShiftEnd";
        public static string ProblemResolved = "ProblemResolved";

    }
}