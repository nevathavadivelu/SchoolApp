angular.module('schoolApp').factory('CourseService', ['$http', 'API', function ($http, API) {
  var url = API + '/courses';
  return {
    getAll: function (search) { return $http.get(url, { params: search ? { search: search } : {} }); },
    get: function (id) { return $http.get(url + '/' + id); },
    create: function (course) { return $http.post(url, course); },
    update: function (course) { return $http.put(url + '/' + course.id, course); },
    remove: function (id) { return $http.delete(url + '/' + id); }
  };
}]);
