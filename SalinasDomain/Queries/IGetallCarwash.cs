using Domain.Models;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
namespace Domain.Queries
{
    public interface IGetallCarwash
    {
        Task<IEnumerable<Carwash>?> ExecuteAsync();

    }
}
