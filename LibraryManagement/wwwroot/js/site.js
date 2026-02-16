// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// jQuery ready function - equivalent to DOMContentLoaded
$(document).ready(function () {
    console.log('jQuery is ready!');
});

// Short form of document ready
$(function () {
    // Your jQuery code here
});

// Common jQuery utility functions for the Library Management System
window.LibraryManagement = {
    // Show loading spinner
    showLoading: function(element) {
        $(element).html('<div class="text-center"><div class="spinner-border text-primary" role="status"><span class="visually-hidden">Loading...</span></div></div>');
    },
    
    // Hide loading and show content
    showContent: function(element, content) {
        $(element).html(content);
    },
    
    // Show alert message
    showAlert: function(message, type = 'info') {
        const alertHtml = `
            <div class="alert alert-${type} alert-dismissible fade show" role="alert">
                ${message}
                <button type="button" class="btn-close" data-bs-dismiss="alert" aria-label="Close"></button>
            </div>
        `;
        $('body').prepend(alertHtml);
    },
    
    // Ajax request wrapper with jQuery
    ajaxPost: function(url, data, successCallback, errorCallback) {
        $.ajax({
            url: url,
            type: 'POST',
            data: data,
            success: function(response) {
                if (typeof successCallback === 'function') {
                    successCallback(response);
                }
            },
            error: function(xhr, status, error) {
                if (typeof errorCallback === 'function') {
                    errorCallback(error);
                } else {
                    console.error('Ajax error:', error);
                }
            }
        });
    }
};

// Example of event delegation with jQuery (useful for dynamically added elements)
$(document).on('click', '.dynamic-button', function() {
    const $this = $(this);
    // Handle click event for dynamically added buttons
    console.log('Dynamic button clicked:', $this.text());
});

// Example of handling form submissions with jQuery
$(document).on('submit', 'form[data-ajax="true"]', function(e) {
    e.preventDefault();
    const $form = $(this);
    const url = $form.attr('action');
    const formData = $form.serialize();
    
    LibraryManagement.ajaxPost(url, formData, 
        function(response) {
        
            console.log('Form submitted successfully');
        },
        function(error) {
        
            console.error('Form submission failed:', error);
        }
    );
});
