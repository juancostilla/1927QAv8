using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Caching;
using ems_app;

namespace ems_app.Services
{
    public static class PermissionService
    {
        private static MemoryCache _cache = MemoryCache.Default;
        private static readonly string CachePrefix = "UserPermissions_";
        private static readonly TimeSpan CacheDuration = TimeSpan.FromMinutes(30);

        // Get combined permission set for a user, cached for performance
        public static HashSet<string> GetCombinedPermissions(int userId)
        {
            string cacheKey = CachePrefix + userId;
            if (_cache.Contains(cacheKey))
            {
                return (HashSet<string>)_cache.Get(cacheKey);
            }
            else
            {
                var roleIDs = GlobalUtil.GetUserRoleIDs(userId);
                var permissions = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

                foreach (var roleId in roleIDs)
                {
                    var rolePermissions = GetPermissionsByRole(roleId);
                    foreach (var perm in rolePermissions)
                    {
                        permissions.Add(perm);
                    }
                }

                _cache.Set(cacheKey, permissions, DateTimeOffset.Now.Add(CacheDuration));
                return permissions;
            }
        }

        // Check if user has a specific permission
        public static bool HasPermission(int userId, string permission)
        {
            var permissions = GetCombinedPermissions(userId);
            return permissions.Contains(permission);
        }

        // Invalidate cached permissions for a user (call when roles change)
        public static void InvalidateCache(int userId)
        {
            string cacheKey = CachePrefix + userId;
            if (_cache.Contains(cacheKey))
            {
                _cache.Remove(cacheKey);
            }
        }

        // Fetch permissions for a role from DB or config
        private static IEnumerable<string> GetPermissionsByRole(int roleId)
        {
            // TODO: Implement DB call or config lookup to get permissions for roleId
            // Placeholder example:
            return GlobalUtil.GetPermissionsForRole(roleId);
        }
    }
}
