(function () {
    'use strict';

    angular
        .module('app')
        .controller('NoSQLEvalCtrl', NoSQLEvalCtrl);

    function NoSQLEvalCtrl($scope, $http, $mdToast, $mdDialog, $sce, GlobalService) {

        var BASE_URL_API = GlobalService.base_WebAPI_URL;

        activate();
        function activate() {
        }


        $scope.TestNoSQL = function () {
            var param = { sAction: ''};
            $http.post(BASE_URL_API + "api/NoSql/TestNoSQL", param).then(function (response) {
                $scope.RepTestNoSQL = response.data;
            });
        }
    }

})();