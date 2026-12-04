angular.module('schoolApp', [])
  .constant('API', '/api')
  .config(['$httpProvider', function ($httpProvider) {
    $httpProvider.interceptors.push('AuthInterceptor');
  }]);
