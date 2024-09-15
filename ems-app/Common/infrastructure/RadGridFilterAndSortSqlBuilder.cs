using System;
using System.Collections.Generic;
using System.Data.Entity.Infrastructure;

namespace ems_app.Common.infrastructure
{
    public class RadGridFilterAndSortSqlBuilder
    {
        private List<string> _filters;

        public RadGridFilterAndSortSqlBuilder()
        {
            _filters = new List<string>();
        }

        public RadGridFilterAndSortSqlBuilder AddFilter(string filterType, string columnName, string value)
        {
            var filterExpression = columnName;
            switch (filterType)
            {
                case "Contains":
                    filterExpression += " LIKE " + SqlString("%" + value + "%");
                    break;
                default:
                    throw new NotImplementedException($"The filter type {filterType} has not been implemented");
            }

            _filters.Add(filterExpression);

            return this;
        }

        public string BuildFilter()
        {
            if (_filters.Count == 0)
            {
                return null;
            }
            else
            {
                var filters = string.Join(" AND ", _filters.ToArray());
                return filters;
            }
        }

        private string SqlString(string value)
        {
            value = value.Replace("'", "''");
            return $"'{value}'";
        }
    }
}