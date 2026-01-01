using E_LearningV3.Models;
using System.Collections.Generic;

namespace E_LearningV3.Services
{
    public class TestimonialService
    {
        public List<Testimonial> GetAll()
        {
            return new List<Testimonial>
            {
                new Testimonial
                {
                    Name = "Amine",
                    Role = "Développeur",
                    Quote = "Les cours sont bien structurés, et le support pédagogique m'a permis de changer de poste en 3 mois.",
                    ImageUrl = "/images/testimonials/user1.svg"
                },
                new Testimonial
                {
                    Name = "Sara",
                    Role = "Data Analyst",
                    Quote = "Interface agréable, contenu pertinent et tuteurs disponibles — très satisfait.",
                    ImageUrl = "/images/testimonials/user2.svg"
                },
                new Testimonial
                {
                    Name = "Youssef",
                    Role = "Designer",
                    Quote = "J'ai trouvé des ressources pratiques et des projets réels pour m'entraîner.",
                    ImageUrl = "/images/testimonials/user3.svg"
                }
            };
        }

        public List<CoursePreview> GetFeaturedCourses()
        {
            return new List<CoursePreview>
            {
                new CoursePreview { CourseId = 1, Title = "Introduction à Python", ShortDescription = "Apprenez Python de zéro avec des projets pratiques.", ImageBase = "/images/home/course1", ImageUrl = "/images/home/course1.jpg", Level = "Débutant", Rating = 4.8 },
                new CoursePreview { CourseId = 2, Title = "Design UX pour débutants", ShortDescription = "Concevez des expériences utilisateurs intuitives.", ImageBase = "/images/home/course2", ImageUrl = "/images/home/course2.jpg", Level = "Intermédiaire", Rating = 4.7 },
                new CoursePreview { CourseId = 3, Title = "Data Science & Machine Learning", ShortDescription = "Appliquez ML sur des jeux de données réels.", ImageBase = "/images/home/course3", ImageUrl = "/images/home/course3.jpg", Level = "Avancé", Rating = 4.9 },
                new CoursePreview { CourseId = 4, Title = "Marketing Digital", ShortDescription = "Stratégies de marketing, SEO et acquisition.", ImageBase = "/images/home/course4", ImageUrl = "/images/home/course4.jpg", Level = "Intermédiaire", Rating = 4.6 },
                new CoursePreview { CourseId = 5, Title = "React pour développeurs", ShortDescription = "Construisez des SPA modernes avec React.", ImageBase = "/images/home/course5", ImageUrl = "/images/home/course5.jpg", Level = "Intermédiaire", Rating = 4.7 },
                new CoursePreview { CourseId = 6, Title = "SQL & Bases de données", ShortDescription = "Maîtrisez SQL pour l'analyse de données.", ImageBase = "/images/home/course6", ImageUrl = "/images/home/course6.jpg", Level = "Débutant", Rating = 4.5 },
                new CoursePreview { CourseId = 7, Title = "AWS Cloud Essentials", ShortDescription = "Comprendre les services AWS et déployer une app.", ImageBase = "/images/home/course7", ImageUrl = "/images/home/course7.jpg", Level = "Intermédiaire", Rating = 4.6 },
                new CoursePreview { CourseId = 8, Title = "Photography Basics", ShortDescription = "Techniques de prise de vue et composition.", ImageBase = "/images/home/course8", ImageUrl = "/images/home/course8.jpg", Level = "Débutant", Rating = 4.4 },
                new CoursePreview { CourseId = 9, Title = "Node.js & Express", ShortDescription = "Créer des APIs performantes avec Node.js.", ImageBase = "/images/home/course9", ImageUrl = "/images/home/course9.jpg", Level = "Intermédiaire", Rating = 4.6 },
                new CoursePreview { CourseId = 10, Title = "Angular avancé", ShortDescription = "Construisez des applications d'entreprise avec Angular.", ImageBase = "/images/home/course10", ImageUrl = "/images/home/course10.jpg", Level = "Avancé", Rating = 4.7 },
                new CoursePreview { CourseId = 11, Title = "Docker & Containers", ShortDescription = "Containerisez vos applications et pipelines CI/CD.", ImageBase = "/images/home/course11", ImageUrl = "/images/home/course11.jpg", Level = "Intermédiaire", Rating = 4.6 },
                new CoursePreview { CourseId = 12, Title = "Cybersecurity Basics", ShortDescription = "Principes de sécurité et bonnes pratiques.", ImageBase = "/images/home/course12", ImageUrl = "/images/home/course12.jpg", Level = "Débutant", Rating = 4.5 },
                new CoursePreview { CourseId = 13, Title = "Product Management", ShortDescription = "De l'idée au produit : stratégie et roadmap.", ImageBase = "/images/home/course13", ImageUrl = "/images/home/course13.jpg", Level = "Intermédiaire", Rating = 4.4 },
                new CoursePreview { CourseId = 14, Title = "Deep Learning avec TensorFlow", ShortDescription = "Construisez et entraînez des réseaux de neurones.", ImageBase = "/images/home/course14", ImageUrl = "/images/home/course14.jpg", Level = "Avancé", Rating = 4.9 },
                new CoursePreview { CourseId = 15, Title = "Communication professionnelle", ShortDescription = "Améliorez vos présentations et négociations.", ImageBase = "/images/home/course15", ImageUrl = "/images/home/course15.jpg", Level = "Débutant", Rating = 4.3 },
                new CoursePreview { CourseId = 16, Title = "Excel pour l'analyse", ShortDescription = "Fonctions avancées et tableaux croisés dynamiques.", ImageBase = "/images/home/course16", ImageUrl = "/images/home/course16.jpg", Level = "Débutant", Rating = 4.4 },
                new CoursePreview { CourseId = 17, Title = "Kotlin pour Android", ShortDescription = "Créez des apps Android modernes avec Kotlin.", ImageBase = "/images/home/course17", ImageUrl = "/images/home/course17.jpg", Level = "Intermédiaire", Rating = 4.6 },
                new CoursePreview { CourseId = 18, Title = "Gestion de projet Agile", ShortDescription = "Scrum, Kanban et bonnes pratiques Agile.", ImageBase = "/images/home/course18", ImageUrl = "/images/home/course18.jpg", Level = "Intermédiaire", Rating = 4.5 },
                new CoursePreview { CourseId = 19, Title = "GraphQL APIs", ShortDescription = "Concevez des APIs flexibles avec GraphQL.", ImageBase = "/images/home/course19", ImageUrl = "/images/home/course19.jpg", Level = "Intermédiaire", Rating = 4.6 },
                new CoursePreview { CourseId = 20, Title = "Animations CSS avancées", ShortDescription = "Créez interfaces engageantes avec CSS et animations.", ImageBase = "/images/home/course20", ImageUrl = "/images/home/course20.jpg", Level = "Intermédiaire", Rating = 4.5 }
            };
        }
    }
}