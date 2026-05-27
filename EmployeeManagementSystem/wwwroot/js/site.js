// Sidebar Toggle
document.addEventListener('DOMContentLoaded', function () {
    const toggleBtn = document.getElementById('sidebarToggle');
    const sidebar = document.getElementById('sidebar');
    if (toggleBtn && sidebar) {
        toggleBtn.addEventListener('click', function () {
            sidebar.classList.toggle('show');
        });
        document.addEventListener('click', function (e) {
            if (window.innerWidth < 993 && !sidebar.contains(e.target) && !toggleBtn.contains(e.target)) {
                sidebar.classList.remove('show');
            }
        });
    }

    // Active menu item highlighting
    const currentPath = window.location.pathname.toLowerCase();
    document.querySelectorAll('.sidebar-menu .menu-item').forEach(function (link) {
        const href = link.getAttribute('href');
        if (href && currentPath.startsWith(href.toLowerCase())) {
            link.classList.add('active');
        }
    });

    // Initialize toastr
    if (typeof toastr !== 'undefined') {
        toastr.options = {
            closeButton: true,
            progressBar: true,
            positionClass: "toast-top-right",
            timeOut: 4000,
            showEasing: "swing",
            hideEasing: "linear",
            showMethod: "fadeIn",
            hideMethod: "fadeOut"
        };
    }

    // Show TempData messages
    const successMsg = document.getElementById('tempSuccess');
    const errorMsg = document.getElementById('tempError');
    if (successMsg && successMsg.value) {
        if (typeof toastr !== 'undefined') toastr.success(successMsg.value);
    }
    if (errorMsg && errorMsg.value) {
        if (typeof toastr !== 'undefined') toastr.error(errorMsg.value);
    }

    // Profile picture preview
    const profileInput = document.getElementById('profilePictureInput');
    const profilePreview = document.getElementById('profilePreview');
    if (profileInput && profilePreview) {
        profileInput.addEventListener('change', function (e) {
            const file = e.target.files[0];
            if (file) {
                const reader = new FileReader();
                reader.onload = function (ev) {
                    profilePreview.src = ev.target.result;
                    profilePreview.style.display = 'block';
                };
                reader.readAsDataURL(file);
            }
        });
    }
});

// SweetAlert delete confirmation
function confirmDelete(formId) {
    if (typeof Swal !== 'undefined') {
        Swal.fire({
            title: 'Are you sure?',
            text: "This action cannot be undone!",
            icon: 'warning',
            showCancelButton: true,
            confirmButtonColor: '#ef4444',
            cancelButtonColor: '#64748b',
            confirmButtonText: 'Yes, delete it!',
            cancelButtonText: 'Cancel'
        }).then((result) => {
            if (result.isConfirmed) {
                document.getElementById(formId).submit();
            }
        });
    } else {
        if (confirm('Are you sure you want to delete this?')) {
            document.getElementById(formId).submit();
        }
    }
    return false;
}

function confirmAction(formId, title, text, confirmText) {
    if (typeof Swal !== 'undefined') {
        Swal.fire({
            title: title || 'Confirm Action',
            text: text || 'Are you sure?',
            icon: 'question',
            showCancelButton: true,
            confirmButtonColor: '#4f46e5',
            cancelButtonColor: '#64748b',
            confirmButtonText: confirmText || 'Yes, proceed!'
        }).then((result) => {
            if (result.isConfirmed) {
                document.getElementById(formId).submit();
            }
        });
    } else {
        if (confirm(text || 'Are you sure?')) {
            document.getElementById(formId).submit();
        }
    }
    return false;
}
