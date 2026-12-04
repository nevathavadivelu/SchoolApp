// Attaches the JWT to every request; clears it on 401 so the UI returns to the login page.
angular.module('schoolApp').factory('AuthInterceptor', ['$q', 'TokenStore', function ($q, TokenStore) {
  return {
    request: function (config) {
      var token = TokenStore.get();
      if (token) {
        config.headers = config.headers || {};
        config.headers.Authorization = 'Bearer ' + token;
      }
      return config;
    },
    responseError: function (rejection) {
      if (rejection.status === 401 && TokenStore.get()) { TokenStore.clear(); }
      return $q.reject(rejection);
    }
  };
}]);
