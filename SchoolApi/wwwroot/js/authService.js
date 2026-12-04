angular.module('schoolApp').factory('AuthService', ['$http', 'API', 'TokenStore', function ($http, API, TokenStore) {
  function role() { var c = TokenStore.claims(); return c ? c.role : null; }
  function name() { var c = TokenStore.claims(); return c ? c.name : null; }

  return {
    login: function (credentials) {
      return $http.post(API + '/auth/login', credentials).then(function (res) {
        TokenStore.set(res.data.token);
        return res.data;
      });
    },
    register: function (data) { return $http.post(API + '/auth/register', data); },
    logout: function () { TokenStore.clear(); },
    isLoggedIn: function () { return !!TokenStore.get(); },
    role: role,
    name: name,
    isTeacher: function () { return role() === 'Teacher'; },
    isStudent: function () { return role() === 'Student'; }
  };
}]);
