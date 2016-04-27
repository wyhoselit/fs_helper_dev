/*
This file in the main entry point for defining Gulp tasks and using Gulp plugins.
Click here to learn more. http://go.microsoft.com/fwlink/?LinkId=518007
http://www.codeproject.com/Articles/1095153/Install-Gulp-and-Bower-using-Visual-Studio-in
*/

var gulp = require('gulp');
//"rimraf" package are used to remove the existing file.  
var gulp_clean = require("rimraf");
//"gulp-concat" package is used to concatenate the declared files.
var gulp_concat = require("gulp-concat");
//"gulp-cssmin" package is used to minify the declared css file. 
var gulp_cssmin = require("gulp-cssmin");
//"gulp-uglify" package is used to rectify the JavaScript files.
var gulp_uglify = require("gulp-uglify");

gulp.task('default', function () {
    // place code for your default task here
});

gulp.task("CleanJs", function (cb) {
    gulp_clean(gulpPaths.concatJsDest, cb);
});

gulp.task("CleanCss", function (cb) {
    gulp_clean(gulpPaths.concatCssDest, cb);
});

gulp.task('CopyJs', function () {
    gulp.src(gulpPaths.copyJs)
    .pipe(gulp.dest('./wwwroot/js'));
});

gulp.task('CopyCss', function () {
    gulp.src(gulpPaths.copyCss)
    .pipe(gulp.dest('./wwwroot/css'));
});

var gulpPaths = {
    webroot: "./wwwroot/"
};

gulpPaths.copyCss = ['./lib/font-awesome/css/*.css', './lib/KheyaJQSlider/css/*.css'];
gulpPaths.copyJs = ['./lib/jquery/dist/*min.js', './lib/KheyaJQSlider/js/*.js'];
gulpPaths.jsSrc = gulpPaths.webroot + "Scripts/**/*.js";
gulpPaths.minJsSrc = gulpPaths.webroot + "Scripts/**/*.min.js";
gulpPaths.cssSrc = gulpPaths.webroot + "css/**/*.css";
gulpPaths.minCssSrc = gulpPaths.webroot + "css/**/*.min.css";
gulpPaths.concatJsDest = gulpPaths.webroot + "Scripts/site.min.js";
gulpPaths.concatCssDest = gulpPaths.webroot + "css/site.min.css";
