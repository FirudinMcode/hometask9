using hometask9.Exceptions;
using hometask9.Models;
using hometask9.Exceptions;
using hometask9.Models;
using System;

namespace hometask9.Models
{
    public class MeetingSchedule
    {
        private Meeting[] _meetings;
        public Meeting[] Meetings => _meetings; // yalnız oxumaq üçün (readonly property)

        public MeetingSchedule()
        {
            _meetings = new Meeting[0];
        }

        public void SetMeeting(string fullName, DateTime from, DateTime to)
        {
            if (from >= to)
                throw new WrongDateIntervalException("FromDate ToDate-dən kiçik olmalıdır!");

            foreach (var meeting in _meetings)
            {
                if (from < meeting.ToDate && to > meeting.FromDate)
                    throw new ReservedDateIntervalException("Bu tarix intervalında artıq görüş var!");
            }

            Array.Resize(ref _meetings, _meetings.Length + 1);
            _meetings[_meetings.Length - 1] = new Meeting(fullName, from, to);
            Console.WriteLine("Yeni meeting əlavə olundu.");
        }

        public void ShowAllMeetings()
        {
            if (_meetings.Length == 0)
            {
                Console.WriteLine("Heç bir meeting yoxdur.");
                return;
            }

            foreach (var meeting in _meetings)
                Console.WriteLine(meeting);
        }
    }
}
