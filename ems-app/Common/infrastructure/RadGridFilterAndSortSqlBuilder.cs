using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ems_app.Common.infrastructure
{
    [Serializable]
    public class RadGridFilterAndSortSqlBuilder
    {
        private List<InputFilter> _filters;

        public RadGridFilterAndSortSqlBuilder()
        {
            _filters = new List<InputFilter>();
        }

        public RadGridFilterAndSortSqlBuilder AddFilter(InputFilter filter)
        {
            _filters.Add(filter);
            return this;
        }

        public OutputFilter BuildFilter()
        {
            if (_filters.Count == 0)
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
                    switch (_filters[i].FilterType)
                    {
                        case "Contains":
                            sql[i] = $"{_filters[i].ColumnName} LIKE @{_filters[i].ColumnName}";
                            paramValue[i] = $"%{_filters[i].Value}%";
                            break;
                        default:
                            throw new NotImplementedException($"The filter type {_filters[i].FilterType} has not been implemented");
                    }

                    paramDefinition[i] = $"@{_filters[i].ColumnName} varchar({_filters[i].ParameterLength})";
                    paramValue[i] = $"'{paramValue[i].Replace("'", "''")}'";
                }
                var filterOutput = new OutputFilter
                {
                    FilterSql = string.Join(" AND ", sql),
                    ParameterDefinitions = string.Join(", ", paramDefinition),
                    ParameterValues = string.Join(", ", paramValue)
                };
                return filterOutput;
            }
        }

        public bool FilterContainsColumn(string columnName)
        {
            if (_filters.Any(f => f.ColumnName == columnName))
            {
                return true;
            }
            return false;
        }

        [Serializable]
        public class OutputFilter
        {
            public string FilterSql { get; set; }
            public string ParameterDefinitions { get; set; }
            public string ParameterValues { get; set; }
        }

        [Serializable]
        public class InputFilter
        {
            public string FilterType { get; set; }
            public string ColumnName { get; set; }
            public string Value { get; set; }
            public int ParameterLength { get; set; }
        }
    }
}