using System;
using System.Collections.Generic;
using System.Linq;
using Telerik.Web.UI;

namespace ems_app.Common.infrastructure
{
    /// <summary>
    /// A class to handle building dynamic sql statements based on the user's filters and sorts on a radgrid.
    /// BuildFilter returns a SqlFilter object that can used in a parameterized where clause within a dynamic sql statement. 
    /// Sql, parameter list and parameter values are returned as part of the object. These can be passed to sp_executesql. Parameterization prevents sql injection.
    /// BuildSort returns a comma separated list of columns and their direction (ASC or DESC) to be used in the order by statement.
    /// </summary>
    [Serializable]
    public class RadGridFilterAndSortSqlBuilder
    {
        private readonly List<RadGridFilter> _filters;
        private readonly List<RadGridSort> _sorts;
        private readonly string[] _excludedColumns;

        public RadGridFilterAndSortSqlBuilder(string[] excludedColumns)
        {
            _filters = new List<RadGridFilter>();
            _sorts = new List<RadGridSort>();
            _excludedColumns = excludedColumns;
        }

        public RadGridFilterAndSortSqlBuilder AddFilter(RadGridFilter filter)
        {
            var existingFilter = _filters.Where(f => f.ColumnName == filter.ColumnName).FirstOrDefault();
            if (existingFilter != null)
            {
                _filters.Remove(existingFilter);
            }
            if (filter.FilterFunction != "NoFilter")
            {
                _filters.Add(filter);
            }
            return this;
        }

        public RadGridFilterAndSortSqlBuilder AddSort(RadGridSort sort)
        {
            var existingSort = _sorts.Where(s => s.ColumnName == sort.ColumnName).FirstOrDefault();
            if (existingSort != null)
            {
                _sorts.Remove(existingSort);
            }
            _sorts.Add(sort);
            return this;
        }
        
        public RadGridFilterAndSortSqlBuilder ClearFilters()
        {
            _filters.Clear();
            return this;
        }

        public RadGridFilterAndSortSqlBuilder ClearSorts()
        {
            _sorts.Clear();
            return this;
        }

        public SqlFilter BuildFilter()
        {
            if (_filters.Count == 0 || FilterContainsExcludedColumn())
            {
                return null;
            }
            else
            {
                var sql = new string[_filters.Count];
                var paramDefinition = new string[_filters.Count];
                var paramValue = new string[_filters.Count];
                for (int i = 0; i < _filters.Count; i++)
                {
                    switch (_filters[i].FilterFunction)
                    {
                        case "Contains":
                            sql[i] = $"{_filters[i].ColumnPrefix}.{_filters[i].ColumnName} LIKE @{_filters[i].ColumnName}";
                            paramValue[i] = $"%{_filters[i].Value}%";
                            break;
                        case "DoesNotContain":
                            sql[i] = $"{_filters[i].ColumnPrefix}.{_filters[i].ColumnName} NOT LIKE @{_filters[i].ColumnName}";
                            paramValue[i] = $"%{_filters[i].Value}%";
                            break;
                        case "StartsWith":
                            sql[i] = $"{_filters[i].ColumnPrefix}.{_filters[i].ColumnName} LIKE @{_filters[i].ColumnName}";
                            paramValue[i] = $"{_filters[i].Value}%";
                            break;
                        case "EndsWith":
                            sql[i] = $"{_filters[i].ColumnPrefix}.{_filters[i].ColumnName} LIKE @{_filters[i].ColumnName}";
                            paramValue[i] = $"%{_filters[i].Value}";
                            break;
                        case "EqualTo":
                            sql[i] = $"{_filters[i].ColumnPrefix}.{_filters[i].ColumnName} = @{_filters[i].ColumnName}";
                            paramValue[i] = $"{_filters[i].Value}";
                            break;
                        case "NotEqualTo":
                            sql[i] = $"{_filters[i].ColumnPrefix}.{_filters[i].ColumnName} <> @{_filters[i].ColumnName}";
                            paramValue[i] = $"{_filters[i].Value}";
                            break;
                        case "GreaterThan":
                            sql[i] = $"{_filters[i].ColumnPrefix}.{_filters[i].ColumnName} > @{_filters[i].ColumnName}";
                            paramValue[i] = $"{_filters[i].Value}";
                            break;
                        case "LessThan":
                            sql[i] = $"{_filters[i].ColumnPrefix}.{_filters[i].ColumnName} < @{_filters[i].ColumnName}";
                            paramValue[i] = $"{_filters[i].Value}";
                            break;
                        case "GreaterThanOrEqualTo":
                            sql[i] = $"{_filters[i].ColumnPrefix}.{_filters[i].ColumnName} >= @{_filters[i].ColumnName}";
                            paramValue[i] = $"{_filters[i].Value}";
                            break;
                        case "LessThanOrEqualTo":
                            sql[i] = $"{_filters[i].ColumnPrefix}.{_filters[i].ColumnName} <= @{_filters[i].ColumnName}";
                            paramValue[i] = $"{_filters[i].Value}";
                            break;
                        case "Between":
                            sql[i] = $"{_filters[i].ColumnPrefix}.{_filters[i].ColumnName} BETWEEN @{_filters[i].ColumnName} AND @{_filters[i].ColumnName}";
                            paramValue[i] = $"{_filters[i].Value}";
                            break;
                        case "NotBetween":
                            sql[i] = $"{_filters[i].ColumnPrefix}.{_filters[i].ColumnName} NOT BETWEEN @{_filters[i].ColumnName} AND @{_filters[i].ColumnName}";
                            paramValue[i] = $"{_filters[i].Value}";
                            break;
                        case "IsEmpty":
                            sql[i] = $"{_filters[i].ColumnPrefix}.{_filters[i].ColumnName} = @{_filters[i].ColumnName}";
                            paramValue[i] = "";
                            break;
                        case "NotIsEmpty":
                            sql[i] = $"{_filters[i].ColumnPrefix}.{_filters[i].ColumnName} <> @{_filters[i].ColumnName}";
                            paramValue[i] = "";
                            break;
                        case "IsNull":
                            sql[i] = $"{_filters[i].ColumnPrefix}.{_filters[i].ColumnName} IS NULL";
                            paramValue[i] = "";
                            break;
                        case "NotIsNull":
                            sql[i] = $"{_filters[i].ColumnPrefix}.{_filters[i].ColumnName} IS NOT NULL";
                            paramValue[i] = "";
                            break;
                        default:
                            throw new NotImplementedException($"The filter type {_filters[i].FilterFunction} has not been implemented");
                    }
                    
                    paramDefinition[i] = $"@{_filters[i].ColumnName} varchar({_filters[i].ParameterLength})";
                    paramValue[i] = $"'{paramValue[i].Replace("'", "''")}'";
                }

                var filterOutput = new SqlFilter
                {
                    FilterSql = string.Join(" AND ", sql),
                    ParameterDefinitions = string.Join(", ", paramDefinition),
                    ParameterValues = string.Join(", ", paramValue)
                };
                return filterOutput;
            }
        }

        public string BuildSort()
        {
            // get the sort expressions as a sql statement
            string sqlSort;
            if (_sorts.Count == 0 || SortContainsExcludedColumn())
            {
                sqlSort = null;
            }
            else
            {
                var sqlSortArray = new string[_sorts.Count];
                for (int i = 0; i < _sorts.Count; i++)
                {
                    sqlSortArray[i] = $"{_sorts[i].ColumnPrefix}.{_sorts[i].ColumnName} {_sorts[i].SortDirection}";
                }
                sqlSort = string.Join(", ", sqlSortArray);
            }

            return sqlSort;
        }

        public bool FilterContainsExcludedColumn()
        {
            if (Array.Exists(_excludedColumns, value => _filters.Any(f => f.ColumnName == value)))
            {
                return true;
            }
            return false;
        }

        public bool SortContainsExcludedColumn()
        {
            if (Array.Exists(_excludedColumns, value => _sorts.Any(s => s.ColumnName == value)))
            {
                return true;
            }
            return false;
        }

        [Serializable]
        public class SqlFilter
        {
            public string FilterSql { get; set; }
            public string ParameterDefinitions { get; set; }
            public string ParameterValues { get; set; }
        }

        [Serializable]
        public class RadGridFilter
        {
            public string FilterFunction { get; set; }
            public string ColumnPrefix { get; set; }
            public string ColumnName { get; set; }
            public string Value { get; set; }
            public int ParameterLength { get; set; }
        }

        [Serializable]
        public class RadGridSort
        {
            public string ColumnPrefix { get; set; }
            public string ColumnName { get; set; }
            public string SortDirection { get; set; }

        }
    }
}