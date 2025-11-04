using hometask9.Exceptions;
using hometask9.Models;
using System;
using System.Text;

namespace hometask9
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            MeetingSchedule schedule = new MeetingSchedule();

            try
            {
                // 1-ci meeting
                schedule.SetMeeting("Firudin Maniyev",
                    new DateTime(2025, 11, 5, 10, 0, 0),
                    new DateTime(2025, 11, 5, 11, 0, 0));

                // 2-ci meeting
                schedule.SetMeeting("Elvin Quliyev",
                    new DateTime(2025, 11, 5, 11, 0, 0),
                    new DateTime(2025, 11, 5, 12, 0, 0));

                // 3-cü meeting — üst-üstə düşür, Exception atacaq
                schedule.SetMeeting("Nigar Abbasova",
                    new DateTime(2025, 11, 5, 10, 30, 0),
                    new DateTime(2025, 11, 5, 11, 30, 0));
            }
            catch (WrongDateIntervalException ex)
            {
                Console.WriteLine($"Xəta: {ex.Message}");
            }
            catch (ReservedDateIntervalException ex)
            {
                Console.WriteLine($"Xəta: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Naməlum xəta baş verdi: {ex.Message}");
            }

            Console.WriteLine("\nBütün görüşlər:");
            schedule.ShowAllMeetings();
        }
    }
}
