using Labb3_AnropaDatabas.Data;
using Labb3_AnropaDatabas.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace Labb3_AnropaDatabas.Services
{
    internal static class DatabaseInteractionService
    {
        public static List<T> GetListOfType<T>(params Expression<Func<T, object>>[] includes) where T : class
        {
            using SchoolDbContext context = new SchoolDbContext();

            IQueryable<T> query = context.Set<T>().AsQueryable();

            if (includes.Length > 0)
            {
                foreach (var includeExpression in includes)
                {
                    query = query.Include(includeExpression).AsQueryable();
                }
            }

            return query.ToList();
        }

        public static void AddToDatabase<T>(T addition) where T : class
        {
            using SchoolDbContext context = new SchoolDbContext();

            context.Add(addition);
            context.SaveChanges();
        }
    }
}
