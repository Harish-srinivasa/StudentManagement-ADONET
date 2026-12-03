module.exports = function (config) {
    config.set({

        basePath: "",

        frameworks: ["jasmine"],

        files: [
            "node_modules/angular/angular.js",
            "node_modules/angular-mocks/angular-mocks.js",
            "wwwroot/app.js",
            "frontend-tests/*.spec.js"
        ],

        reporters: ["progress"],

        port: 9876,

        colors: true,

        logLevel: config.LOG_INFO,

        autoWatch: false,

        browsers: ["ChromeHeadless"],

        singleRun: true,

        concurrency: Infinity
    });
};