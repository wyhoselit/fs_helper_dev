/// <reference path="bower_components/jquery/dist/jquery.min.js" />
/// <reference path="bower_components/angular-dialog-service/dist/dialogs-default-translations.min.js" />
/*
This file in the main entry point for defining Gulp tasks and using Gulp plugins.
Click here to learn more. http://go.microsoft.com/fwlink/?LinkId=518007
http://www.codeproject.com/Articles/1095153/Install-Gulp-and-Bower-using-Visual-Studio-in
http://clubmate.fi/bower-and-gulp-match-made-in-heaven-also/
https://www.npmjs.com/search?q=gulp-bower
https://github.com/zont/gulp-bower
http://andy-carter.com/blog/a-beginners-guide-to-package-manager-bower-and-using-gulp-to-manage-components
*/

var gulp = require("gulp");
// Include plugins
var plugins = require("gulp-load-plugins")({
    pattern: ["gulp-*", "gulp.*","main-bower-files"],
    replaceString: /\bgulp[\-.]/
});

// Define default destination folder
var config = {
    sassPath: "./resources/sass",
    bowerDir: "./bower_components/",
    dest: "./wwwroot/lib/"
}; //JavaScript
gulp.task("js", function() {
    debug = true;
    var jsFiles = ["src/js/*"];
    //.concat(jsFiles)
    gulp.src(plugins.mainBowerFiles())
        //.pipe()
        //.pipe(plugins.filter(["**/*.js",  "!*angular.js"]))
        .pipe(plugins.print())
        .pipe(plugins.concat("main.js"))
        .pipe(plugins.uglify())
        .pipe(gulp.dest(config.dest + "js"));

    //gulp.src(config.bowerDir + "/angular/angular.min.js")
    //    .pipe(plugins.print())
    //    .pipe(gulp.dest(config.dest + "js"));

    gulp.src(config.bowerDir + "/angular-dialog-service/dist/dialogs-default-translations.min.js")
        .pipe(gulp.dest(config.dest + "js"));

    gulp.src(config.bowerDir + "/jquery/dist/jquery.min.js")
        .pipe(gulp.dest(config.dest + "js"));
    gulp.src(config.bowerDir + "/jquery/dist/jquery.min.map")
        .pipe(gulp.dest(config.dest + "js"));
    //gulp.src(config.bowerDir + '/StickyTableHeaders/js/jquery.stickytableheaders.min.js')
    //     .pipe(gulp.dest(config.dest + 'js'));

});

gulp.task("css", function() {
    var cssFiles = ["src/css/*"];

    gulp.src(plugins.mainBowerFiles().concat(cssFiles))
        .pipe(plugins.filter("**/*.css"))
        .pipe(plugins.print())
        .pipe(plugins.concat("main.css"))
        .pipe(plugins.minify())
        .pipe(gulp.dest(config.dest + "css"));

    //gulp.src(config.bowerDir + 'bootstrap/dist/css/*.min.css')
    //     //.pipe(plugins.minify())
    //     .pipe(gulp.dest(config.dest + 'bootstrap/css'));

    gulp.src(config.bowerDir + "bootstrap/dist/css/bootstrap.css.map")
        //.pipe(plugins.minify())
        .pipe(gulp.dest(config.dest + "css"));


    gulp.src(config.bowerDir + "admin-lte/dist/css/skins/*.min.css")
        //.pipe(plugins.minify())
        .pipe(gulp.dest(config.dest + "admin-lte/css/skins"));

    gulp.src(config.bowerDir + "font-awesome/css/*.min.css")
        //.pipe(plugins.minify())
        .pipe(gulp.dest(config.dest + "font-awesome/css"));

});

gulp.task("icons", function() {

    gulp.src(config.bowerDir + "/bootstrap/dist/fonts/**.*")
        .pipe(plugins.print())
        .pipe(gulp.dest(config.dest + "fonts"));

    gulp.src(config.bowerDir + "/font-awesome/fonts/**.*")
        .pipe(gulp.dest(config.dest + "font-awesome/fonts"));
    gulp.src(config.bowerDir + "/ionicons/fonts/**.*")
        .pipe(gulp.dest(config.dest + "ionicons/fonts"));
});
// Watch for changes in files
gulp.task("watch", function() {
    gulp.watch(config.bowerDir + "/**", ["js", "css", "icons"]);

    //http://andy-carter.com/blog/automatically-load-gulp-plugins-with-gulp-load-plugins
    //// Watch .js files
    //gulp.watch(src + 'js/*.js', ['js']);
    //// Watch .scss files
    //gulp.watch(src + 'scss/*.scss', ['sass']);
    //// Watch image files
    //gulp.watch(src + 'images/**/*', ['images']);
});


gulp.task("default", ["js", "icons", "css"]); //,'watch'


gulp.task("html", ["styles"], function() {
    //https://github.com/jonkemp/gulp-useref/issues/60#issuecomment-77535822

    var assets = $.useref.assets({ searchPath: [".tmp", "app", "."] });

    return gulp.src("app/*.html")
        .pipe(assets)
        .pipe($.if("*.js", $.uglify()))
        .pipe($.if("*.css", $.csso()))
        .pipe(assets.restore())
        .pipe($.useref())
        .pipe($.if("*.html", $.minifyHtml({ conditionals: true, loose: true })))
        .pipe(gulp.dest(config.dest));
});


gulp.task("mainBowerCopy", function() {
    return gulp.src(plugins.mainBowerFiles(),
        { base: "./bower_components" })
        .pipe(gulp.dest(config.dest));
});

//http://stackoverflow.com/questions/32824381/parse-main-bower-files-js-css-scss-images-to-distribution-via-gulp
//copy bower assets that need copying
gulp.task("bower:assets", function() {
    return gulp.src(plugins.mainBowerFiles(), {
            base: "./bower_components"
        })
        .pipe(filter([
            "**/*.{png,gif,svg,jpeg,jpg,woff,eot,ttf}",
            "!foundation/**/*",
            "!compass-mixins/**/*"
        ]))
        .pipe(gulp.dest(config.dest));
});

//generate bower stylesheets with correct asset paths
gulp.task("bower:styles", function() {
    return gulp.src(mainBowerFiles(), {
            base: "./bower_components"
        })
        .pipe(filter([
            "**/*.{css,scss}",
            "!foundation/**/*",
            "!compass-mixins/**/*"
        ]))
        .pipe(foreach(function(stream, file) {
            var dirName = path.dirname(file.path);
            return stream
                .pipe(rework(reworkUrl(function(url) {
                    var fullUrl = path.join(dirName, url);
                    if (fs.existsSync(fullUrl)) {
                        bowerCopyFiles.push(fullUrl);
                        console.log(path.relative("css", fullUrl).replace(/bower_components/, config.dest));
                        return path.relative("css", fullUrl).replace(/bower_components/, config.dest);
                    }
                    return url;
                })));
        }))
        .pipe(sourcemaps.init())
        .pipe(concat("bower.css"))
        .pipe(minifyCss())
        .pipe(sourcemaps.write("./map"))
        .pipe(gulp.dest(config.dest + "css"));
});