// DNU Resource Booker - Main JavaScript File

// Global variables
let currentUser = null;
let isLoading = false;

// Initialize when document is ready
$(document).ready(function () {
  initializeApp();
  setupEventListeners();
  setupToastNotifications();
});

// Initialize application
function initializeApp() {
  console.log("DNU Resource Booker initialized");

  // Add fade-in animation to cards
  $(".card").addClass("fade-in");

  // Initialize tooltips
  var tooltipTriggerList = [].slice.call(
    document.querySelectorAll('[data-bs-toggle="tooltip"]')
  );
  var tooltipList = tooltipTriggerList.map(function (tooltipTriggerEl) {
    return new bootstrap.Tooltip(tooltipTriggerEl);
  });

  // Initialize popovers
  var popoverTriggerList = [].slice.call(
    document.querySelectorAll('[data-bs-toggle="popover"]')
  );
  var popoverList = popoverTriggerList.map(function (popoverTriggerEl) {
    return new bootstrap.Popover(popoverTriggerEl);
  });
}

// Setup event listeners
function setupEventListeners() {
  // Form validation
  $("form").on("submit", function (e) {
    if (!validateForm(this)) {
      e.preventDefault();
      showToast("Vui lòng kiểm tra lại thông tin nhập vào", "error");
    }
  });

  // Auto-hide alerts
  $(".alert").delay(5000).fadeOut();

  // Calendar slot selection
  $(".calendar-slot").on("click", function () {
    if ($(this).hasClass("slot-available")) {
      $(".slot-selected")
        .removeClass("slot-selected")
        .addClass("slot-available");
      $(this).removeClass("slot-available").addClass("slot-selected");

      // Update form fields if they exist
      const timeSlot = $(this).data("time");
      if (timeSlot) {
        $("#startTime").val(timeSlot.start);
        $("#endTime").val(timeSlot.end);
      }
    }
  });

  // Search functionality
  $("#searchForm").on("submit", function (e) {
    e.preventDefault();
    performSearch();
  });

  // Real-time search
  let searchTimeout;
  $("#searchInput").on("input", function () {
    clearTimeout(searchTimeout);
    searchTimeout = setTimeout(() => {
      performSearch();
    }, 500);
  });
}

// Form validation
function validateForm(form) {
  let isValid = true;
  const requiredFields = $(form).find("[required]");

  requiredFields.each(function () {
    const field = $(this);
    const value = field.val().trim();

    if (!value) {
      field.addClass("is-invalid");
      isValid = false;
    } else {
      field.removeClass("is-invalid");
    }
  });

  // Email validation
  const emailField = $(form).find('input[type="email"]');
  if (emailField.length && emailField.val()) {
    const emailRegex = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
    if (!emailRegex.test(emailField.val())) {
      emailField.addClass("is-invalid");
      isValid = false;
    }
  }

  // Password confirmation validation
  const passwordField = $(form).find('input[name="MatKhau"]');
  const confirmPasswordField = $(form).find('input[name="XacNhanMatKhau"]');

  if (passwordField.length && confirmPasswordField.length) {
    if (passwordField.val() !== confirmPasswordField.val()) {
      confirmPasswordField.addClass("is-invalid");
      isValid = false;
    }
  }

  return isValid;
}

// Search functionality
function performSearch() {
  const searchTerm = $("#searchInput").val();
  const resourceType = $("#resourceType").val();
  const capacity = $("#capacity").val();
  const status = $("#status").val();

  // Show loading
  showLoading();

  // Make AJAX request
  $.ajax({
    url: "/TaiNguyen/Search",
    method: "GET",
    data: {
      tuKhoa: searchTerm,
      loaiTaiNguyen: resourceType,
      sucChua: capacity,
      trangThai: status,
    },
    success: function (response) {
      updateSearchResults(response);
      hideLoading();
    },
    error: function () {
      showToast("Có lỗi xảy ra khi tìm kiếm", "error");
      hideLoading();
    },
  });
}

// Update search results
function updateSearchResults(data) {
  const resultsContainer = $("#searchResults");

  if (data.length === 0) {
    resultsContainer.html(
      '<div class="text-center text-muted py-4">Không tìm thấy kết quả nào</div>'
    );
    return;
  }

  let html = "";
  data.forEach(function (item) {
    html += `
            <div class="col-md-6 col-lg-4 mb-3">
                <div class="card h-100">
                    <div class="card-body">
                        <h6 class="card-title">${item.ten}</h6>
                        <p class="card-text small text-muted">${item.moTa}</p>
                        <p class="card-text">
                            <i class="fas fa-map-marker-alt me-1"></i>${
                              item.viTri
                            }<br>
                            <i class="fas fa-users me-1"></i>Sức chứa: ${
                              item.sucChua
                            }
                        </p>
                        <div class="d-flex justify-content-between align-items-center">
                            <span class="badge ${
                              item.khaDung ? "bg-success" : "bg-danger"
                            }">
                                ${item.khaDung ? "Khả dụng" : "Không khả dụng"}
                            </span>
                            <a href="/TaiNguyen/ChiTiet/${
                              item.id
                            }" class="btn btn-sm btn-outline-primary">
                                <i class="fas fa-calendar-day me-1"></i>Xem lịch
                            </a>
                        </div>
                    </div>
                </div>
            </div>
        `;
  });

  resultsContainer.html(html);
}

// Booking functionality
function submitBooking() {
  const formData = {
    taiNguyenId: $("#taiNguyenId").val(),
    ngaySuDung: $("#ngaySuDung").val(),
    thoiGianBatDau: $("#thoiGianBatDau").val(),
    thoiGianKetThuc: $("#thoiGianKetThuc").val(),
    mucDichSuDung: $("#mucDichSuDung").val(),
    ghiChu: $("#ghiChu").val(),
  };

  if (!validateBookingForm(formData)) {
    showToast("Vui lòng điền đầy đủ thông tin", "error");
    return;
  }

  showLoading();

  $.ajax({
    url: "/DatCho/TaoDatCho",
    method: "POST",
    data: formData,
    success: function (response) {
      if (response.success) {
        showToast("Đặt chỗ thành công!", "success");
        setTimeout(() => {
          window.location.href = "/DatCho/LichSu";
        }, 2000);
      } else {
        showToast(response.message || "Đặt chỗ thất bại", "error");
      }
      hideLoading();
    },
    error: function () {
      showToast("Có lỗi xảy ra khi đặt chỗ", "error");
      hideLoading();
    },
  });
}

// Validate booking form
function validateBookingForm(data) {
  return (
    data.taiNguyenId &&
    data.ngaySuDung &&
    data.thoiGianBatDau &&
    data.thoiGianKetThuc &&
    data.mucDichSuDung
  );
}

// Loading indicators
function showLoading() {
  isLoading = true;
  $("body").append(
    '<div id="loadingOverlay" class="position-fixed top-0 start-0 w-100 h-100 bg-dark bg-opacity-50 d-flex align-items-center justify-content-center" style="z-index: 9999;"><div class="spinner-border text-light" role="status"><span class="visually-hidden">Loading...</span></div></div>'
  );
}

function hideLoading() {
  isLoading = false;
  $("#loadingOverlay").remove();
}

// Toast notifications
function setupToastNotifications() {
  // Create toast container if it doesn't exist
  if ($("#toastContainer").length === 0) {
    $("body").append(
      '<div id="toastContainer" class="toast-container position-fixed top-0 end-0 p-3"></div>'
    );
  }
}

function showToast(message, type = "info") {
  const toastId = "toast-" + Date.now();
  const bgClass =
    type === "success"
      ? "bg-success"
      : type === "error"
      ? "bg-danger"
      : type === "warning"
      ? "bg-warning"
      : "bg-info";

  const toastHtml = `
        <div id="${toastId}" class="toast align-items-center text-white ${bgClass} border-0" role="alert" aria-live="assertive" aria-atomic="true">
            <div class="d-flex">
                <div class="toast-body">
                    ${message}
                </div>
                <button type="button" class="btn-close btn-close-white me-2 m-auto" data-bs-dismiss="toast" aria-label="Close"></button>
            </div>
        </div>
    `;

  $("#toastContainer").append(toastHtml);

  const toast = new bootstrap.Toast(document.getElementById(toastId));
  toast.show();

  // Auto remove after 5 seconds
  setTimeout(() => {
    $(`#${toastId}`).remove();
  }, 5000);
}

// Utility functions
function formatDate(date) {
  return new Date(date).toLocaleDateString("vi-VN");
}

function formatTime(time) {
  return time.substring(0, 5);
}

function formatDateTime(dateTime) {
  const date = new Date(dateTime);
  return date.toLocaleString("vi-VN");
}

// Export functions for global use
window.DNUResourceBooker = {
  showToast,
  showLoading,
  hideLoading,
  submitBooking,
  performSearch,
  formatDate,
  formatTime,
  formatDateTime,
};
