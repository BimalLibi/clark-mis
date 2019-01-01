if (!window.app) {
    window.app = {};
}

window.app.qualityModule = (function ($) {
    var onDocumentReady = function () {

    }

    Vue.component('quality-summary', {
        props: ['questionsummary'],
        template:
            `<span>Total Questions</span><span>{{questionsummary.totalQuestions}}</span>
             <span>Answered</span><span>{{questionsummary.answeredQuestions}}</span>
             <span>Issues Found</span><span>{{questionsummary.issuesFound}}</span>
             <span>Issues Remaining</span><span>{{questionsummary.issuesRemaining}}</span>`
    });

    var createVueInstance = function(el) {
        //console.log("gs" + goalsSource);
        //console.log(goalsSource);
        var app = new Vue({
            el: el,
            data: {

            },
            computed: {
            },
            methods: {

            },
            watch: {
            }
        });

        return app;
    }

    return {
        onDocumentReady: onDocumentReady,
        createVueInstance: createVueInstance
    };
}(jQuery));