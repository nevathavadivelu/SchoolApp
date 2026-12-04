module.exports = function (config) {
  config.set({
    basePath: '',
    frameworks: ['jasmine'],
    files: [
      'node_modules/angular/angular.js',
      'node_modules/angular-mocks/angular-mocks.js',
      '../SchoolApi/wwwroot/js/app.js',
      '../SchoolApi/wwwroot/js/**/*.js',
      'specs/helpers.js',
      'specs/**/*.spec.js'
    ],
    browsers: ['ChromeHeadless'],
    reporters: ['progress'],
    singleRun: true
  });
};
