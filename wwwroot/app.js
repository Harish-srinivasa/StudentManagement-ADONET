var app = angular.module("studentApp", []);

// JWT HTTP Interceptor
app.factory("authInterceptor", function ($window) {

    return {
        request: function (config) {

            var token = $window.sessionStorage.getItem("token");

            if (token && config.url.indexOf("/api/") === 0) {
                config.headers = config.headers || {};
                config.headers.Authorization = "Bearer " + token;
            }

            return config;
        }
    };
});

app.config(function ($httpProvider) {
    $httpProvider.interceptors.push("authInterceptor");
});

// Authentication Service
app.factory("AuthService", function ($http) {

    return {
        register: function (data) {
            return $http.post("/api/auth/register", data);
        },

        login: function (data) {
            return $http.post("/api/auth/login", data);
        }
    };
});

// Student Service
app.factory("StudentService", function ($http) {

    return {
        getAll: function () {
            return $http.get("/api/students");
        },

        create: function (data) {
            return $http.post("/api/students", data);
        },

        update: function (id, data) {
            return $http.put("/api/students/" + id, data);
        },

        remove: function (id) {
            return $http.delete("/api/students/" + id);
        }
    };
});

// Main Controller
app.controller("MainController",
    function ($scope, $window, AuthService, StudentService) {

        $scope.page = "login";
        $scope.loginData = {};
        $scope.registerData = {};
        $scope.studentForm = {};
        $scope.students = [];
        $scope.years = [1, 2, 3, 4];
        $scope.editing = false;
        $scope.message = "";
        $scope.isError = false;

        $scope.loggedIn =
            !!$window.sessionStorage.getItem("token");

        $scope.user = JSON.parse(
            $window.sessionStorage.getItem("user") || "{}"
        );

        function showMessage(message, isError) {
            $scope.message = message;
            $scope.isError = isError;
        }

        function handleError(error) {

            if (error.status === 401 && $scope.loggedIn) {
                $scope.logout();
                showMessage("Session expired. Please login again.", true);
                return;
            }

            var message = error.data && error.data.message;

            showMessage(message || "Operation failed. Check your inputs.", true);
        }

        function formatDate(date) {

            if (!(date instanceof Date)) {
                return date;
            }

            var year = date.getFullYear();
            var month = String(date.getMonth() + 1).padStart(2, "0");
            var day = String(date.getDate()).padStart(2, "0");

            return year + "-" + month + "-" + day;
        }

        // Change Login/Register Page
        $scope.changePage = function (page) {
            $scope.page = page;
            $scope.message = "";
        };

        // Registration
        $scope.register = function () {

            var data = angular.copy($scope.registerData);
            data.dateOfBirth = formatDate(data.dateOfBirth);

            AuthService.register(data).then(

                function (response) {

                    $scope.registerData = {};
                    $scope.page = "login";

                    showMessage(
                        response.data.message,
                        false
                    );
                },

                handleError
            );
        };

        // Login
        $scope.login = function () {

            AuthService.login($scope.loginData).then(

                function (response) {

                    var data = response.data;

                    $window.sessionStorage.setItem(
                        "token", data.token
                    );

                    $scope.user = {
                        userId: data.userId,
                        name: data.name,
                        email: data.email,
                        role: data.role
                    };

                    $window.sessionStorage.setItem(
                        "user",
                        JSON.stringify($scope.user)
                    );

                    $scope.loggedIn = true;
                    $scope.loginData = {};

                    showMessage("Login successful", false);

                    $scope.loadStudents();
                },

                handleError
            );
        };

        // Logout
        $scope.logout = function () {

            $window.sessionStorage.removeItem("token");
            $window.sessionStorage.removeItem("user");

            $scope.loggedIn = false;
            $scope.user = {};
            $scope.students = [];
            $scope.loginData = {};
            $scope.page = "login";

            $scope.resetForm();

            showMessage("Logged out successfully", false);
        };

        // READ
        $scope.loadStudents = function () {

            StudentService.getAll().then(

                function (response) {
                    $scope.students = response.data;
                },

                handleError
            );
        };

        // CREATE and UPDATE
        $scope.saveStudent = function () {

            if ($scope.user.role !== "Teacher") {
                return;
            }

            var data = angular.copy($scope.studentForm);
            data.dateOfBirth = formatDate(data.dateOfBirth);

            var request;

            if ($scope.editing) {

                request = StudentService.update(
                    data.studentId, data
                );

            } else {

                request = StudentService.create(data);
            }

            request.then(

                function (response) {

                    showMessage(
                        response.data.message,
                        false
                    );

                    $scope.resetForm();
                    $scope.loadStudents();
                },

                handleError
            );
        };

        // EDIT
        $scope.editStudent = function (student) {

            if ($scope.user.role !== "Teacher") {
                return;
            }

            $scope.studentForm = angular.copy(student);

            var dateParts = student.dateOfBirth
                .substring(0, 10).split("-");

            $scope.studentForm.dateOfBirth = new Date(
                Number(dateParts[0]),
                Number(dateParts[1]) - 1,
                Number(dateParts[2])
            );

            $scope.editing = true;
            $scope.message = "";

            $window.scrollTo(0, 0);
        };

        // DELETE
        $scope.deleteStudent = function (id) {

            if ($scope.user.role !== "Teacher") {
                return;
            }

            if (!$window.confirm("Delete this student record?")) {
                return;
            }

            StudentService.remove(id).then(

                function (response) {

                    showMessage(
                        response.data.message,
                        false
                    );

                    $scope.resetForm();
                    $scope.loadStudents();
                },

                handleError
            );
        };

        // Reset Form
        $scope.resetForm = function () {
            $scope.studentForm = {};
            $scope.editing = false;
        };

        // Restore Session
        if ($scope.loggedIn) {
            $scope.loadStudents();
        }

    });