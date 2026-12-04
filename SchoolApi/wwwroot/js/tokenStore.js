// Stores the JWT and decodes its claims. Has no $http dependency (avoids circular DI with the interceptor).
angular.module('schoolApp').factory('TokenStore', ['$window', function ($window) {
  var KEY = 'school_jwt';

  function get() { return $window.localStorage.getItem(KEY); }
  function set(t) { $window.localStorage.setItem(KEY, t); }
  function clear() { $window.localStorage.removeItem(KEY); }

  function claims() {
    var token = get();
    if (!token) { return null; }
    try {
      var payload = token.split('.')[1].replace(/-/g, '+').replace(/_/g, '/');
      return JSON.parse(decodeURIComponent(escape($window.atob(payload))));
    } catch (e) { return null; }
  }

  return { get: get, set: set, clear: clear, claims: claims };
}]);
