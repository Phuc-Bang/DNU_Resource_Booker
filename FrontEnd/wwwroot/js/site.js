// site.js - Common JavaScript functions for DNU Resource Booker

document.addEventListener("DOMContentLoaded", function () {
  // Initialize mobile menu
  initMobileMenu();

  // Initialize toast notifications
  initToastNotifications();

  // Initialize smooth scrolling
  initSmoothScrolling();

  // Initialize form validation
  initFormValidation();
});

// Mobile menu functionality
function initMobileMenu() {
  const mobileMenuBtn = document.getElementById("mobileMenuBtn");
  const mobileMenu = document.getElementById("mobileMenu");

  if (mobileMenuBtn && mobileMenu) {
    mobileMenuBtn.addEventListener("click", () => {
      mobileMenu.classList.toggle("hidden");
    });

    // Close mobile menu when clicking outside
    document.addEventListener("click", (e) => {
      if (
        mobileMenu &&
        !mobileMenu.contains(e.target) &&
        !mobileMenuBtn.contains(e.target)
      ) {
        mobileMenu.classList.add("hidden");
      }
    });
  }
}

// Toast notification functionality
function initToastNotifications() {
  const toast = document.getElementById("toast");
  const closeToast = document.getElementById("closeToast");

  if (toast && closeToast) {
    closeToast.addEventListener("click", () => {
      toast.classList.add("hidden");
    });

    // Auto-hide toast after 5 seconds
    setTimeout(() => {
      if (toast && !toast.classList.contains("hidden")) {
        toast.classList.add("hidden");
      }
    }, 5000);
  }
}

// Smooth scrolling for anchor links
function initSmoothScrolling() {
  document.querySelectorAll('a[href^="#"]').forEach((anchor) => {
    anchor.addEventListener("click", function (e) {
      e.preventDefault();
      const target = document.querySelector(this.getAttribute("href"));
      if (target) {
        target.scrollIntoView({
          behavior: "smooth",
        });
      }
    });
  });
}

// Form validation
function initFormValidation() {
  const forms = document.querySelectorAll("form[data-validate]");

  forms.forEach((form) => {
    form.addEventListener("submit", function (e) {
      if (!validateForm(this)) {
        e.preventDefault();
      }
    });
  });
}

// Validate form fields
function validateForm(form) {
  let isValid = true;
  const requiredFields = form.querySelectorAll("[required]");

  requiredFields.forEach((field) => {
    if (!field.value.trim()) {
      showFieldError(field, "Trường này là bắt buộc");
      isValid = false;
    } else {
      clearFieldError(field);
    }
  });

  // Email validation
  const emailFields = form.querySelectorAll('input[type="email"]');
  emailFields.forEach((field) => {
    if (field.value && !isValidEmail(field.value)) {
      showFieldError(field, "Email không hợp lệ");
      isValid = false;
    }
  });

  return isValid;
}

// Show field error
function showFieldError(field, message) {
  clearFieldError(field);

  const errorDiv = document.createElement("div");
  errorDiv.className = "text-red-600 text-sm mt-1";
  errorDiv.textContent = message;

  field.parentNode.appendChild(errorDiv);
  field.classList.add("border-red-500");
}

// Clear field error
function clearFieldError(field) {
  const errorDiv = field.parentNode.querySelector(".text-red-600");
  if (errorDiv) {
    errorDiv.remove();
  }
  field.classList.remove("border-red-500");
}

// Email validation
function isValidEmail(email) {
  const emailRegex = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
  return emailRegex.test(email);
}

// Show toast notification
function showToast(message, type = "success") {
  const toast = document.getElementById("toast");
  if (toast) {
    const toastMessage = document.getElementById("toastMessage");
    if (toastMessage) {
      toastMessage.textContent = message;
    }

    // Update toast classes based on type
    toast.className = `fixed right-4 top-20 z-50 transition-all duration-300 px-4 py-2 rounded-lg shadow-lg`;

    switch (type) {
      case "success":
        toast.classList.add("bg-green-500", "text-white");
        break;
      case "error":
        toast.classList.add("bg-red-500", "text-white");
        break;
      case "warning":
        toast.classList.add("bg-yellow-500", "text-white");
        break;
      default:
        toast.classList.add("bg-blue-500", "text-white");
    }

    toast.classList.remove("hidden");

    // Auto-hide after 5 seconds
    setTimeout(() => {
      toast.classList.add("hidden");
    }, 5000);
  }
}

// Show loading spinner
function showLoading(element) {
  if (element) {
    element.innerHTML = '<div class="spinner"></div>';
    element.disabled = true;
  }
}

// Hide loading spinner
function hideLoading(element, originalText) {
  if (element) {
    element.innerHTML = originalText || "Submit";
    element.disabled = false;
  }
}

// Format date for display
function formatDate(dateString) {
  const date = new Date(dateString);
  return date.toLocaleDateString("vi-VN", {
    year: "numeric",
    month: "2-digit",
    day: "2-digit",
    hour: "2-digit",
    minute: "2-digit",
  });
}

// Format currency
function formatCurrency(amount) {
  return new Intl.NumberFormat("vi-VN", {
    style: "currency",
    currency: "VND",
  }).format(amount);
}

// Debounce function for search inputs
function debounce(func, wait) {
  let timeout;
  return function executedFunction(...args) {
    const later = () => {
      clearTimeout(timeout);
      func(...args);
    };
    clearTimeout(timeout);
    timeout = setTimeout(later, wait);
  };
}

// Confirm action
function confirmAction(
  message = "Bạn có chắc chắn muốn thực hiện hành động này?"
) {
  return confirm(message);
}

// Get URL parameters
function getUrlParameter(name) {
  const urlParams = new URLSearchParams(window.location.search);
  return urlParams.get(name);
}

// Set URL parameter
function setUrlParameter(name, value) {
  const url = new URL(window.location);
  url.searchParams.set(name, value);
  window.history.pushState({}, "", url);
}

// Remove URL parameter
function removeUrlParameter(name) {
  const url = new URL(window.location);
  url.searchParams.delete(name);
  window.history.pushState({}, "", url);
}

// Copy to clipboard
function copyToClipboard(text) {
  if (navigator.clipboard) {
    navigator.clipboard
      .writeText(text)
      .then(() => {
        showToast("Đã sao chép vào clipboard", "success");
      })
      .catch(() => {
        showToast("Không thể sao chép", "error");
      });
  } else {
    // Fallback for older browsers
    const textArea = document.createElement("textarea");
    textArea.value = text;
    document.body.appendChild(textArea);
    textArea.select();
    try {
      document.execCommand("copy");
      showToast("Đã sao chép vào clipboard", "success");
    } catch (err) {
      showToast("Không thể sao chép", "error");
    }
    document.body.removeChild(textArea);
  }
}

// Export functions to global scope
window.DNUUtils = {
  showToast,
  showLoading,
  hideLoading,
  formatDate,
  formatCurrency,
  debounce,
  confirmAction,
  getUrlParameter,
  setUrlParameter,
  removeUrlParameter,
  copyToClipboard,
};
