using System;

namespace AirlineTicketingBasic.Models
{
    public abstract class BaseEntity
    {
        private int _id;

        public int Id
        {
            get => _id;
            set
            {
                if (value <= 0)
                    throw new ArgumentException("Ідентифікатор запису має бути додатним числом.");
                _id = value;
            }
        }

        protected BaseEntity(int id)
        {
            Id = id;
        }
    }

    public enum ServiceClass
    {
        Economy = 1,
        Comfort = 2,
        Business = 3
    }
}