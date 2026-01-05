// Enrollments Management JavaScript
(function() {
    'use strict';

    // DOM Elements
    const searchInput = document.getElementById('searchInput');
    const courseFilter = document.getElementById('courseFilter');
    const statusFilter = document.getElementById('statusFilter');
    const exportBtn = document.getElementById('exportBtn');
    const refreshBtn = document.getElementById('refreshBtn');
    const enrollmentsTableBody = document.getElementById('enrollmentsTableBody');
    const emptyState = document.getElementById('emptyState');
    const studentModal = new bootstrap.Modal(document.getElementById('studentModal'));
    const studentModalBody = document.getElementById('studentModalBody');
    const sendMessageFromModal = document.getElementById('sendMessageFromModal');

    let currentStudentId = null;
    let currentStudentEmail = null;

    // Initialize
    document.addEventListener('DOMContentLoaded', function() {
        initializeEventListeners();
        updateEmptyState();
    });

    function initializeEventListeners() {
        // Search input
        if (searchInput) {
            searchInput.addEventListener('input', debounce(filterTable, 300));
        }

        // Course filter
        if (courseFilter) {
            courseFilter.addEventListener('change', filterTable);
        }

        // Status filter
        if (statusFilter) {
            statusFilter.addEventListener('change', filterTable);
        }

        // Export button
        if (exportBtn) {
            exportBtn.addEventListener('click', exportToCSV);
        }

        // Refresh button
        if (refreshBtn) {
            refreshBtn.addEventListener('click', function() {
                location.reload();
            });
        }

        // View buttons
        document.querySelectorAll('.btn-view').forEach(btn => {
            btn.addEventListener('click', function() {
                const studentId = this.dataset.studentId;
                const courseId = this.dataset.courseId;
                showStudentDetails(studentId, courseId);
            });
        });

        // Message buttons
        document.querySelectorAll('.btn-message').forEach(btn => {
            btn.addEventListener('click', function() {
                const email = this.dataset.studentEmail;
                sendMessage(email);
            });
        });

        // Stats buttons
        document.querySelectorAll('.btn-stats').forEach(btn => {
            btn.addEventListener('click', function() {
                const studentId = this.dataset.studentId;
                const courseId = this.dataset.courseId;
                showStudentDetails(studentId, courseId);
            });
        });

        // Send message from modal
        if (sendMessageFromModal) {
            sendMessageFromModal.addEventListener('click', function() {
                if (currentStudentEmail) {
                    sendMessage(currentStudentEmail);
                }
            });
        }
    }

    function filterTable() {
        const searchTerm = searchInput.value.toLowerCase().trim();
        const selectedCourse = courseFilter.value;
        const selectedStatus = statusFilter.value;

        const rows = enrollmentsTableBody.querySelectorAll('.enrollment-row');
        let visibleCount = 0;

        rows.forEach(row => {
            const studentName = row.dataset.studentName || '';
            const studentEmail = row.dataset.studentEmail || '';
            const courseId = row.dataset.courseName || '';
            const status = row.dataset.status || '';

            const matchesSearch = !searchTerm || 
                studentName.includes(searchTerm) || 
                studentEmail.includes(searchTerm);

            const matchesCourse = !selectedCourse || courseId === selectedCourse;
            const matchesStatus = !selectedStatus || 
                (selectedStatus === 'Active' && status === 'active') ||
                (selectedStatus === 'Inactive' && status === 'inactive') ||
                (selectedStatus === 'Completed' && status === 'completed');

            if (matchesSearch && matchesCourse && matchesStatus) {
                row.style.display = '';
                visibleCount++;
            } else {
                row.style.display = 'none';
            }
        });

        updateEmptyState(visibleCount);
    }

    function updateEmptyState(visibleCount) {
        const rows = enrollmentsTableBody.querySelectorAll('.enrollment-row');
        const count = visibleCount !== undefined ? visibleCount : 
            Array.from(rows).filter(r => r.style.display !== 'none').length;

        if (count === 0 && rows.length > 0) {
            emptyState.style.display = 'block';
            enrollmentsTableBody.closest('.table-responsive').style.display = 'none';
        } else {
            emptyState.style.display = 'none';
            enrollmentsTableBody.closest('.table-responsive').style.display = 'block';
        }
    }

    async function showStudentDetails(studentId, courseId) {
        currentStudentId = studentId;
        
        // Show modal with loading state
        studentModalBody.innerHTML = `
            <div class="text-center py-5">
                <div class="spinner-border text-primary" role="status">
                    <span class="visually-hidden">Loading...</span>
                </div>
                <p class="mt-3 text-muted">Loading student details...</p>
            </div>
        `;
        studentModal.show();

        try {
            const response = await fetch(`/Prof/GetStudentDetails?studentId=${studentId}&courseId=${courseId}`);
            
            if (!response.ok) {
                throw new Error('Failed to load student details');
            }

            const data = await response.json();
            currentStudentEmail = data.student.email;

            // Render student details
            renderStudentDetails(data);
        } catch (error) {
            console.error('Error loading student details:', error);
            studentModalBody.innerHTML = `
                <div class="alert alert-danger">
                    <h6>Error</h6>
                    <p>Failed to load student details. Please try again.</p>
                </div>
            `;
        }
    }

    function renderStudentDetails(data) {
        const { student, enrollment, course, chapters, quizScores, totalChapters, completedChapters } = data;

        const chaptersHtml = chapters.map(ch => `
            <div class="chapter-item ${ch.completed ? 'completed' : ''}">
                <span>${ch.title}</span>
                <span class="chapter-status ${ch.completed ? 'completed' : 'pending'}">
                    ${ch.completed ? '✓ Completed' : '○ Pending'}
                </span>
            </div>
        `).join('');

        const quizScoresHtml = quizScores.length > 0 ? quizScores.map(quiz => {
            const scoreClass = quiz.score >= 80 ? 'excellent' : 
                             quiz.score >= 60 ? 'good' : 'needs-improvement';
            return `
                <div class="quiz-score-item">
                    <div>
                        <div class="fw-semibold">${quiz.quizTitle}</div>
                        <div class="text-muted small">${quiz.chapterTitle}</div>
                        <div class="text-muted small">${quiz.passedAt}</div>
                    </div>
                    <div class="quiz-score-value ${scoreClass}">${quiz.score}%</div>
                </div>
            `;
        }).join('') : '<p class="text-muted">No quiz scores yet.</p>';

        studentModalBody.innerHTML = `
            <div class="student-detail-header">
                <img src="${student.avatar}" 
                     alt="${student.name}" 
                     class="student-detail-avatar"
                     onerror="this.src='https://ui-avatars.com/api/?name=${student.name}&background=0d6efd&color=fff'">
                <div class="student-detail-info">
                    <h4>${student.name}</h4>
                    <p>${student.email}</p>
                </div>
            </div>

            <div class="progress-section">
                <h6 class="section-title">
                    <svg width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2">
                        <path d="M22 11.08V12a10 10 0 1 1-5.93-9.14"></path>
                        <polyline points="22 4 12 14.01 9 11.01"></polyline>
                    </svg>
                    Course Progress
                </h6>
                <div class="progress-wrapper">
                    <div class="progress progress-modern" style="height: 12px;">
                        <div class="progress-bar ${enrollment.progress >= 100 ? 'bg-success' : enrollment.progress >= 50 ? 'bg-info' : 'bg-warning'}" 
                             role="progressbar" 
                             style="width: ${enrollment.progress}%"
                             aria-valuenow="${enrollment.progress}" 
                             aria-valuemin="0" 
                             aria-valuemax="100">
                        </div>
                    </div>
                    <span class="progress-text">${enrollment.progress}%</span>
                </div>
                <div class="mt-2 text-muted small">
                    <strong>Status:</strong> ${enrollment.status} | 
                    <strong>Enrolled:</strong> ${enrollment.enrollmentDate}
                </div>
            </div>

            <div class="chapters-section">
                <h6 class="section-title">
                    <svg width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2">
                        <path d="M4 19.5A2.5 2.5 0 0 1 6.5 17H20"></path>
                        <path d="M6.5 2H20v20H6.5A2.5 2.5 0 0 1 4 19.5v-15A2.5 2.5 0 0 1 6.5 2z"></path>
                    </svg>
                    Chapters Progress (${completedChapters}/${totalChapters})
                </h6>
                ${chaptersHtml || '<p class="text-muted">No chapters available.</p>'}
            </div>

            <div class="quiz-scores-section">
                <h6 class="section-title">
                    <svg width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2">
                        <line x1="18" y1="20" x2="18" y2="10"></line>
                        <line x1="12" y1="20" x2="12" y2="4"></line>
                        <line x1="6" y1="20" x2="6" y2="14"></line>
                    </svg>
                    Quiz Scores
                </h6>
                ${quizScoresHtml}
            </div>
        `;
    }

    function sendMessage(email) {
        window.location.href = `mailto:${email}?subject=Course Inquiry`;
    }

    function exportToCSV() {
        const rows = Array.from(enrollmentsTableBody.querySelectorAll('.enrollment-row'))
            .filter(row => row.style.display !== 'none');

        if (rows.length === 0) {
            alert('No data to export');
            return;
        }

        const headers = ['Student Name', 'Email', 'Course', 'Enrollment Date', 'Progress', 'Status', 'Last Activity'];
        const csvRows = [headers.join(',')];

        rows.forEach(row => {
            const cells = row.querySelectorAll('td');
            const studentName = cells[0].querySelector('.fw-semibold')?.textContent.trim() || '';
            const email = cells[0].querySelector('.text-muted')?.textContent.trim() || '';
            const course = cells[1].querySelector('.fw-semibold')?.textContent.trim() || '';
            const enrollmentDate = cells[2].textContent.trim();
            const progress = cells[3].querySelector('.progress-text')?.textContent.trim() || '';
            const status = row.dataset.status || '';
            const lastActivity = cells[4].textContent.trim();

            csvRows.push([
                `"${studentName}"`,
                `"${email}"`,
                `"${course}"`,
                enrollmentDate,
                progress,
                status,
                `"${lastActivity}"`
            ].join(','));
        });

        const csvContent = csvRows.join('\n');
        const blob = new Blob([csvContent], { type: 'text/csv;charset=utf-8;' });
        const link = document.createElement('a');
        const url = URL.createObjectURL(blob);
        
        link.setAttribute('href', url);
        link.setAttribute('download', `enrollments_${new Date().toISOString().split('T')[0]}.csv`);
        link.style.visibility = 'hidden';
        document.body.appendChild(link);
        link.click();
        document.body.removeChild(link);
    }

    // Utility: Debounce function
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
})();
