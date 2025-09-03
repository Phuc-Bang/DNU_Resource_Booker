// auth.js

// Dummy user database (for demo purpose)
const users = [
    {
        email: "SV12345@dainam.edu.vn",
        password: "12345678", // In production, never store plain passwords!
        name: "Nguyễn Văn A",
        role: "student"
    }
];

// Helper: Find user by email
function findUserByEmail(email) {
    return users.find(user => user.email === email);
}

// Login function
function login(email, password) {
    const user = findUserByEmail(email);
    if (user && user.password === password) {
        // Simulate login success (set session, etc.)
        localStorage.setItem("user", JSON.stringify(user));
        return { success: true, user };
    }
    return { success: false, message: "Email hoặc mật khẩu không đúng." };
}

// Registration function
function register(name, email, password, role = "student") {
    if (findUserByEmail(email)) {
        return { success: false, message: "Email đã được đăng ký." };
    }
    if (password.length < 8) {
        return { success: false, message: "Mật khẩu phải có ít nhất 8 ký tự." };
    }
    const newUser = { name, email, password, role };
    users.push(newUser);
    localStorage.setItem("user", JSON.stringify(newUser));
    return { success: true, user: newUser };
}

// Logout function
function logout() {
    localStorage.removeItem("user");
}

// Check login status
function getCurrentUser() {
    return JSON.parse(localStorage.getItem("user"));
}

// Export functions for use in HTML
window.auth = {
    login,
    register,
    logout,
    getCurrentUser
};

// Simple frontend-only authentication logic (demo purpose)

function showAuthModal(type = 'login') {
    let modal = document.getElementById('authModal');
    if (!modal) {
        modal = document.createElement('div');
        modal.id = 'authModal';
        modal.className = 'fixed inset-0 bg-gray-800 bg-opacity-75 flex items-center justify-center z-50';
        modal.innerHTML = `
            <div class="bg-white rounded-xl w-full max-w-sm p-8 mx-4 relative">
                <button id="closeAuthModal" class="absolute top-3 right-3 text-gray-400 hover:text-gray-700 text-xl">&times;</button>
                <h3 class="text-2xl font-bold text-dnuBlue mb-4">${type === 'login' ? 'Đăng nhập' : 'Đăng ký tài khoản'}</h3>
                <form id="authForm" class="space-y-4">
                    ${type === 'register' ? `
                        <div>
                            <label class="block mb-1 font-medium">Họ tên</label>
                            <input type="text" name="fullname" class="w-full p-3 border rounded-lg" required>
                        </div>
                        <div>
                            <label class="block mb-1 font-medium">Email</label>
                            <input type="email" name="email" class="w-full p-3 border rounded-lg" required>
                        </div>
                        <div>
                            <label class="block mb-1 font-medium">Vai trò</label>
                            <select name="role" class="w-full p-3 border rounded-lg" required>
                                <option value="student">Sinh viên</option>
                                <option value="teacher">Giảng viên</option>
                                <option value="admin">Admin</option>
                            </select>
                        </div>
                        <div>
                            <label class="block mb-1 font-medium">Mật khẩu</label>
                            <input type="password" name="password" class="w-full p-3 border rounded-lg" required>
                        </div>
                        <button type="submit" class="w-full bg-dnuBlue text-white p-3 rounded-lg hover:bg-dnuLightBlue">
                            Đăng ký
                        </button>
                    ` : `
                        <div>
                            <label class="block mb-1 font-medium">Email</label>
                            <input type="email" name="email" class="w-full p-3 border rounded-lg" required>
                        </div>
                        <div>
                            <label class="block mb-1 font-medium">Mật khẩu</label>
                            <input type="password" name="password" class="w-full p-3 border rounded-lg" required>
                        </div>
                        <button type="submit" class="w-full bg-dnuBlue text-white p-3 rounded-lg hover:bg-dnuLightBlue">
                            Đăng nhập
                        </button>
                    `}
                </form>
                <div class="mt-4 text-center text-sm">
                    ${type === 'login'
                        ? 'Chưa có tài khoản? <a href="#" id="switchToRegister" class="text-dnuBlue underline">Đăng ký</a>'
                        : 'Đã có tài khoản? <a href="#" id="switchToLogin" class="text-dnuBlue underline">Đăng nhập</a>'}
                </div>
            </div>
        `;
        document.body.appendChild(modal);
    } else {
        modal.querySelector('h3').textContent = type === 'login' ? 'Đăng nhập' : 'Đăng ký tài khoản';
        modal.querySelector('form').innerHTML = type === 'register'
            ? `
                <div>
                    <label class="block mb-1 font-medium">Họ tên</label>
                    <input type="text" name="fullname" class="w-full p-3 border rounded-lg" required>
                </div>
                <div>
                    <label class="block mb-1 font-medium">Email</label>
                    <input type="email" name="email" class="w-full p-3 border rounded-lg" required>
                </div>
                <div>
                    <label class="block mb-1 font-medium">Vai trò</label>
                    <select name="role" class="w-full p-3 border rounded-lg" required>
                        <option value="student">Sinh viên</option>
                        <option value="teacher">Giảng viên</option>
                        <option value="admin">Admin</option>
                    </select>
                </div>
                <div>
                    <label class="block mb-1 font-medium">Mật khẩu</label>
                    <input type="password" name="password" class="w-full p-3 border rounded-lg" required>
                </div>
                <button type="submit" class="w-full bg-dnuBlue text-white p-3 rounded-lg hover:bg-dnuLightBlue">
                    Đăng ký
                </button>
            `
            : `
                <div>
                    <label class="block mb-1 font-medium">Email</label>
                    <input type="email" name="email" class="w-full p-3 border rounded-lg" required>
                </div>
                <div>
                    <label class="block mb-1 font-medium">Mật khẩu</label>
                    <input type="password" name="password" class="w-full p-3 border rounded-lg" required>
                </div>
                <button type="submit" class="w-full bg-dnuBlue text-white p-3 rounded-lg hover:bg-dnuLightBlue">
                    Đăng nhập
                </button>
            `;
        modal.classList.remove('hidden');
    }

    // Close modal
    modal.querySelector('#closeAuthModal').onclick = () => modal.classList.add('hidden');

    // Switch form
    const switchToRegister = modal.querySelector('#switchToRegister');
    if (switchToRegister) switchToRegister.onclick = (e) => { e.preventDefault(); showAuthModal('register'); };
    const switchToLogin = modal.querySelector('#switchToLogin');
    if (switchToLogin) switchToLogin.onclick = (e) => { e.preventDefault(); showAuthModal('login'); };

    // Handle form submit
    modal.querySelector('#authForm').onsubmit = async function (e) {
        e.preventDefault();
        if (type === 'login') {
            // Demo: accept any email/password
            localStorage.setItem('user', JSON.stringify({ email: this.email.value }));
            modal.classList.add('hidden');
            location.reload();
        } else {
            // Đăng ký với role
            const fullname = this.fullname.value;
            const email = this.email.value;
            const password = this.password.value;
            const role = this.role.value;
            // Gọi API backend
            const res = await fetch('http://localhost:3000/api/register', {
                method: 'POST',
                headers: { 'Content-Type': 'application/json' },
                body: JSON.stringify({ name: fullname, email, password, role })
            });
            if (res.ok) {
                const user = await res.json();
                localStorage.setItem('user', JSON.stringify(user));
                modal.classList.add('hidden');
                location.reload();
            } else {
                alert('Đăng ký thất bại');
            }
        }
    };
}

// Auto show login if not logged in
window.addEventListener('DOMContentLoaded', () => {
    const user = localStorage.getItem('user');
    if (!user) {
        showAuthModal('login');
        // Hide main content until login
        document.querySelector('main').style.display = 'none';
        document.querySelector('header').style.display = 'none';
        document.querySelector('footer').style.display = 'none';
    } else {
        // Show user info
        const userObj = JSON.parse(user);
        const userName = userObj.fullname || 'Người dùng';
        const userEmail = userObj.email || '';
        const userBox = document.querySelector('.sm\\:flex.items-center.bg-dnuLightBlue');
        if (userBox) {
            userBox.querySelector('span').textContent = userName;
        }
        document.querySelector('main').style.display = '';
        document.querySelector('header').style.display = '';
        document.querySelector('footer').style.display = '';

        if (userObj.role === 'admin') {
            // Hiện nút quản trị
            // document.getElementById('adminBtn').style.display = 'block';
        }
        if (userObj.role === 'teacher') {
            // Hiện chức năng phê duyệt
        }
    }

    // Đăng xuất
    const logoutBtn = document.getElementById('logoutBtn');
    if (logoutBtn) {
        logoutBtn.onclick = () => {
            localStorage.removeItem('user');
            location.reload();
        };
    }
});