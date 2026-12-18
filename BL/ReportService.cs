using DAL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using AppointmentList = DataStructures.LinkedList.LinkedList<BL.clsAppointment>;


namespace BL
{
    public class ReportService
    {
        // retrieve data from database 
        // datatable   to  linkedlist 
        private AppointmentList List(DataTable dt)
        {
            AppointmentList list = new AppointmentList();
            foreach (DataRow row in dt.Rows)
            {
                list.InsertAtEnd(new clsAppointment(
                    Convert.ToInt32(row["AppointmentID"]),
                    Convert.ToInt32(row["PatientID"]),
                    Convert.ToInt32(row["DoctorID"]),
                    (DateTime)row["AppointmentDate"],
                    (TimeSpan)row["StartTime"],
                    (TimeSpan)row["EndTime"],
                    (enAppointmentStatus)Convert.ToInt32(row["Status"])));
            }
            return list;
        }
        // data base will make the filter 
        //  for none -->  if he just want a report include avery thing 
        public AppointmentList GetAllAppointments()
        {
            return List(AppointmentsData.GetAllAppointments());
        }

        // app for spacific date 

        public AppointmentList GetAppointmentsByDate(DateTime date)
        {
            return List(AppointmentsData.GetAppointmentsBYDate(date));
        }
        // spacific doctor 
        public AppointmentList GetAppointmentsByDoctor(int doctorID)
        {
            return List(AppointmentsData.GetAppointmentsByDoctorID(doctorID));
        }
        // state 

        public AppointmentList GetAppointmentsByStatus(enAppointmentStatus status)
        {
            return List(AppointmentsData.GetAppointmentsByStatus((byte)status));
        }

        // now we need to tell merge sort how to compare 


        private int Compare(clsAppointment a, clsAppointment b)
        {
            if (a.AppointmentDate != b.AppointmentDate)
                return b.AppointmentDate.CompareTo(a.AppointmentDate);   // newest day first
            else
                return a.StartTime.CompareTo(b.StartTime);                   // same day --> earlier time first
        }
        // sort 

        public void sort(AppointmentList list)
        {
            list.MergeSort(Compare);
        }

        // counters 
        //  i made one loop to counts three statues 
        public void CountStatuses(AppointmentList list, out int completed, out int cancelled, out int upcoming)
        {
            completed = 0;
            cancelled = 0;
            upcoming = 0;   //  upcoming == confirmed 

            for (int i = 0; i < list.Length; i++)
            {
                if (list[i].Status == enAppointmentStatus.Completed)
                    completed++;
                else if (list[i].Status == enAppointmentStatus.Cancelled)
                    cancelled++;
                else if (list[i].Status == enAppointmentStatus.Confirmed)
                    upcoming++;
            }




        }
    }
}


    





